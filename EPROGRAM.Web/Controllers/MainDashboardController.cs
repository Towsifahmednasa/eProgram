using System;
using System.Collections.Generic;
using System.Data;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.BLL.Services.Dashboard;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Dashboard;
using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Dashboard;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class MainDashboardController : Controller
    {
        private readonly IMainDashboardService _service;

        public MainDashboardController()
        {
            _service = new MainDashboardService(new MainDashboardRepository());
        }

        [HttpGet]
        public IActionResult MainDashboard()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SignboardStatusDetail(string? status, DateTime? fromDate, DateTime? toDate)
        {
            ViewBag.Status = status ?? string.Empty;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd") ?? string.Empty;
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd") ?? string.Empty;
            return View();
        }

        [HttpGet]
        public JsonResult GetGreenStarSignboardStatusDetails(string? status, DateTime? fromDate, DateTime? toDate, int? areaOfficeId, int? districtId, int? thanaId)
        {
            BaseResponse resp = _service.GetGreenStarSignboardStatusDetails(status, fromDate, toDate, areaOfficeId, districtId, thanaId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message });
            }

            var s = resp as SuccessResponse<List<SignboardStatusDetailDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<SignboardStatusDetailDao>() });
        }

        [HttpGet]
        public JsonResult GetMainDashboardTabs()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetProgramTabs(loginUserId.Value);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<MainDashboardProgramTabDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<MainDashboardProgramTabDao>()
            });
        }

        [HttpGet]
        public JsonResult GetMainDashboardData(int? programId, DateTime? fromDate, DateTime? toDate, int? bspRegionalOfficeId, int? bspAreaOfficeId, int? bspDistrictId, int? bspThanaId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetDashboardData(loginUserId.Value, programId, fromDate, toDate, bspRegionalOfficeId, bspAreaOfficeId, bspDistrictId, bspThanaId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<MainDashboardDataDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new MainDashboardDataDao()
            });
        }

        [HttpGet]
        public JsonResult GetBspCoverageRegionalOfficeDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            try
            {
                var repo = new RegionalOfficeRepository();
                var regionalOffices = repo.GetAll()
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.RegionalOfficeName)
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = regionalOffices
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load regional office dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetBspCoverageAreaOfficeDropdown(int? regionalOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            try
            {
                var areaOffices = new List<AreaOfficeDao>();
                if (regionalOfficeId.HasValue && regionalOfficeId.Value > 0)
                {
                    var repo = new AreaOfficeRepository();
                    areaOffices = repo.GetByRegional(regionalOfficeId.Value)
                        .Where(x => x.IsActive)
                        .OrderBy(x => x.AreaOfficeName)
                        .ToList();
                }

                return Json(new
                {
                    success = true,
                    data = areaOffices
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load area office dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetBspCoverageDistrictDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            try
            {
                var repo = new GeoDistrictRepository();
                List<GeoDistrictDao> districts = repo.GetAll()
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.DistrictName)
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = districts
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load district dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetBspCoverageThanaDropdown(int? districtId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            try
            {
                var repo = new GeoThanaRepository();
                List<GeoThanaDao> thanas = districtId.HasValue && districtId.Value > 0
                    ? repo.GetByDistrict(districtId.Value)
                    : repo.GetAll();

                thanas = thanas
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.ThanaName)
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = thanas
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load thana dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetBspCoverageRows(int? programId, DateTime? fromDate, DateTime? toDate, int? regionalOfficeId, int? areaOfficeId, int? districtId, int? thanaId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetBlueStarBspCoverageRows(programId, fromDate, toDate, regionalOfficeId, areaOfficeId, districtId, thanaId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<MainDashboardBlueStarAreaDistrictDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<MainDashboardBlueStarAreaDistrictDao>()
            });
        }

        [HttpGet]
        public JsonResult GetRoseStarActiveDistrictRows(int? programId, int? divisionId, DateTime? fromDate, DateTime? toDate)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetRoseStarActiveDistrictRows(programId, divisionId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<MainDashboardLabelValueDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<MainDashboardLabelValueDao>()
            });
        }

        [HttpGet]
        public JsonResult GetRoseStarPoFoVisitRows(int? programId, int? areaOfficeId, DateTime? fromDate, DateTime? toDate)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetRoseStarPoFoVisitRows(programId, fromDate, toDate, areaOfficeId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<MainDashboardVisitedNonVisitedDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<MainDashboardVisitedNonVisitedDao>()
            });
        }

        [HttpGet]
        public JsonResult GetSalesAreaOfficeDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? dt = db.GetDataTable("sp_Office_Area_DDL");
                db.SqlConnectionClose();

                var data = new List<AreaOfficeDao>();
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        data.Add(new AreaOfficeDao
                        {
                            AreaOfficeId = dt.Columns.Contains("AreaOfficeId") && row["AreaOfficeId"] != DBNull.Value
                                ? Convert.ToInt32(row["AreaOfficeId"])
                                : 0,
                            AreaOfficeName = dt.Columns.Contains("AreaOfficeName")
                                ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                                : string.Empty
                        });
                    }
                }

                return Json(new
                {
                    success = true,
                    data
                });
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return Json(new
                {
                    success = false,
                    message = "Failed to load area office dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetESalesAreaOfficeDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? dt = db.GetDataTable("sp_Office_Area_ESales_DDL");
                db.SqlConnectionClose();

                var data = new List<object>();
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        int areaOfficeId = dt.Columns.Contains("AreaOfficeId") && row["AreaOfficeId"] != DBNull.Value
                            ? Convert.ToInt32(row["AreaOfficeId"])
                            : 0;
                        string areaOfficeName = dt.Columns.Contains("AreaOfficeName") && row["AreaOfficeName"] != DBNull.Value
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty;

                        if (areaOfficeId <= 0 || string.IsNullOrWhiteSpace(areaOfficeName))
                        {
                            continue;
                        }

                        data.Add(new
                        {
                            AreaOfficeId = areaOfficeId,
                            AreaOfficeName = areaOfficeName
                        });
                    }
                }

                return Json(new
                {
                    success = true,
                    data
                });
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return Json(new
                {
                    success = false,
                    message = "Failed to load E-Sales area office dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetGreenStarSalesVolumeRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetGreenStarSalesVolumeRows(fromDate, toDate, areaOfficeId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<MainDashboardMonthYearCompareDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<MainDashboardMonthYearCompareDao>()
            });
        }

        [HttpGet]
        public JsonResult GetSalesRevenueRows(string starType, DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetSalesRevenueRows(starType, fromDate, toDate, areaOfficeId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<MainDashboardMonthYearCompareDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<MainDashboardMonthYearCompareDao>()
            });
        }

        [HttpGet]
        public JsonResult GetPinkStarTrainingStatusRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.GetPinkStarTrainingStatusRows(fromDate, toDate, areaOfficeId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<MainDashboardTargetAchievementDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<MainDashboardTargetAchievementDao>() });
        }

        [HttpGet]
        public JsonResult GetSalesPoFoDropdown(string? areaOfficeId = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? dt = db.GetDataTable("sp_PO_FO_DDL");
                db.SqlConnectionClose();

                var data = new List<object>();
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        data.Add(new
                        {
                            UserId = dt.Columns.Contains("UserId") && row["UserId"] != DBNull.Value
                                ? Convert.ToInt32(row["UserId"])
                                : 0,
                            UserName = dt.Columns.Contains("UserName")
                                ? Convert.ToString(row["UserName"]) ?? string.Empty
                                : string.Empty
                        });
                    }
                }

                return Json(new
                {
                    success = true,
                    data
                });
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return Json(new
                {
                    success = false,
                    message = "Failed to load PO-FO dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetESalesPoFoDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? dt = db.GetDataTable("sp_PO_FO_ESales_DDL");
                db.SqlConnectionClose();

                var data = new List<object>();
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string programOfficerId = dt.Columns.Contains("ProgramOfficerID") && row["ProgramOfficerID"] != DBNull.Value
                            ? Convert.ToString(row["ProgramOfficerID"]) ?? string.Empty
                            : string.Empty;
                        string programOfficer = dt.Columns.Contains("ProgramOfficer") && row["ProgramOfficer"] != DBNull.Value
                            ? Convert.ToString(row["ProgramOfficer"]) ?? string.Empty
                            : string.Empty;

                        if (string.IsNullOrWhiteSpace(programOfficerId) || string.IsNullOrWhiteSpace(programOfficer))
                        {
                            continue;
                        }

                        data.Add(new
                        {
                            UserId = programOfficerId,
                            UserName = programOfficer,
                            ProgramOfficerID = programOfficerId,
                            ProgramOfficer = programOfficer
                        });
                    }
                }

                return Json(new
                {
                    success = true,
                    data
                });
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return Json(new
                {
                    success = false,
                    message = "Failed to load E-Sales PO-FO dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetESalesProductDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? dt = db.GetDataTable("sp_Product_ESales_DDL");
                db.SqlConnectionClose();

                var data = new List<object>();
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string productCode = dt.Columns.Contains("ProductCode") && row["ProductCode"] != DBNull.Value
                            ? Convert.ToString(row["ProductCode"]) ?? string.Empty
                            : string.Empty;
                        string product = dt.Columns.Contains("Product") && row["Product"] != DBNull.Value
                            ? Convert.ToString(row["Product"]) ?? string.Empty
                            : string.Empty;

                        if (string.IsNullOrWhiteSpace(productCode) || string.IsNullOrWhiteSpace(product))
                        {
                            continue;
                        }

                        data.Add(new
                        {
                            ProductCode = productCode,
                            Product = product
                        });
                    }
                }

                return Json(new
                {
                    success = true,
                    data
                });
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return Json(new
                {
                    success = false,
                    message = "Failed to load E-Sales product dropdown.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetBlueStarSalesRows(
            DateTime? fromDate,
            DateTime? toDate,
            int? areaOfficeId,
            string? programOfficerId,
            string? productCode)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.GetBlueStarSalesRows(
                fromDate,
                toDate,
                areaOfficeId,
                programOfficerId,
                productCode);
            return Json(resp);
        }
    }
}
