using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;

using EPROGRAM.BLL.Interfaces.Geo;
using EPROGRAM.BLL.Services.Geo;
using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class GeoDistrictController : Controller
    {
        private readonly IGeoDistrict _service;
        private readonly GeoDivisionRepository _divisionRepo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "GeoDistrict";
        private const string MenuActionName = "GeoDistrictList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        private MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission();
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return permission;
            }

            var db = new EPROGRAM.DAL.DataAccess.DataAccessManager();
            try
            {
                db.SqlConnectionOpen(EPROGRAM.DAL.DataAccess.DataBase.CSTL_ERP_DB);

                var dt = db.GetDataTable(
                    PermissionSpName,
                    new List<System.Data.SqlClient.SqlParameter>
                    {
                        new System.Data.SqlClient.SqlParameter("@LoginUserId", loginUserId.Value),
                        new System.Data.SqlClient.SqlParameter("@ControllerName", MenuControllerName),
                        new System.Data.SqlClient.SqlParameter("@ActionName", MenuActionName)
                    });

                if (dt == null || dt.Rows.Count == 0)
                {
                    return permission;
                }

                var row = dt.Rows[0];
                permission.CanAdd = row["CanAdd"] != System.DBNull.Value && System.Convert.ToBoolean(row["CanAdd"]);
                permission.CanEdit = row["CanEdit"] != System.DBNull.Value && System.Convert.ToBoolean(row["CanEdit"]);
                permission.CanView = row["CanView"] != System.DBNull.Value && System.Convert.ToBoolean(row["CanView"]);
                return permission;
            }
            catch
            {
                return permission;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }
        public GeoDistrictController()
        {
            // 🔹 pass both repos to match:
            // GeoDistrictService(GeoDistrictRepository, GeoDivisionRepository)

            var districtRepo = new GeoDistrictRepository();
            _divisionRepo = new GeoDivisionRepository();

            _service = new GeoDistrictService(districtRepo, _divisionRepo);
        }

        // ---------- DEFAULT: /GeoDistrict -> List page ----------
        [HttpGet]
        public IActionResult Index()
        {
            return View("GeoDistrictList");
        }

        [HttpGet]
        public IActionResult GeoDistrictList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        // ---------- Entry page: /GeoDistrict/GeoDistrictEntry/{id?} ----------
        [HttpGet]
        public IActionResult GeoDistrictEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.DistrictId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult DivisionGet_DDL()
        {
            try
            {
                var districtRepo = new GeoDistrictRepository();
                var list = districtRepo.GetDivisionDropdown();

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load divisions.",
                    errors = new[] { ex.Message }
                });
            }
        }


        // ---- Get all thana by District (dropdown / other uses) ----
        [HttpGet]
        public JsonResult GetByDivision(int divisionId)
        {
            BaseResponse resp = _service.GetByDivision(divisionId);

            if (!resp.Success)
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });

            var s = resp as SuccessResponse<List<GeoDistrictDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<GeoDistrictDao>()
            });
        }
        // ==================== CRUD JSON ====================

        [HttpGet]
        public JsonResult GetAll()
        {
            BaseResponse resp = _service.GetAll();

            if (!resp.Success)
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });

            var s = resp as SuccessResponse<List<GeoDistrictDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<GeoDistrictDao>()
            });
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            BaseResponse resp = _service.GetById(id);

            if (!resp.Success)
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });

            var s = resp as SuccessResponse<GeoDistrictDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpPost]
        public JsonResult Save(int districtId, int divisionId, string districtName, bool isActive)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var model = new GeoDistrictDao
            {
                DistrictId = districtId,
                DivisionId = divisionId,
                DistrictName = districtName,
                IsActive = isActive,
                EntryBy = userId.Value,
                UpdateBy = userId.Value
            };

            BaseResponse resp = _service.Save(model, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            BaseResponse resp = _service.Delete(id, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }
    }
}
