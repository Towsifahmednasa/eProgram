using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.BLL.Services.Dashboard;
using EPROGRAM.DAL.Repositories.Dashboard;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Dashboard;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class FieldOperationController : Controller
    {
        private readonly IFieldOperationDashboardService _service;

        public FieldOperationController()
        {
            _service = new FieldOperationDashboardService(new FieldOperationDashboardRepository());
        }

        [HttpGet]
        public IActionResult FieldOperationDashboard()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetFieldOperationDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            BaseResponse resp = _service.GetDashboardData(programId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<FieldOperationDashboardDataDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new FieldOperationDashboardDataDao()
            });
        }

        [HttpGet]
        public JsonResult GetProgramDropdown()
        {
            BaseResponse resp = _service.GetProgramDropdown();
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<FieldOperationProgramWiseActiveCountDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<FieldOperationProgramWiseActiveCountDao>()
            });
        }

        [HttpGet]
        public JsonResult GetPoFoDropdown()
        {
            BaseResponse resp = _service.GetPoFoDropdown();
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<FieldOperationPoFoDropdownDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<FieldOperationPoFoDropdownDao>()
            });
        }

        [HttpGet]
        public JsonResult GetTrainingAreaOfficeDropdown()
        {
            try
            {
                var repo = new AreaOfficeRepository();
                List<AreaOfficeDao> data = repo.GetDropdown();
                return Json(new
                {
                    success = true,
                    data
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load area office dropdown data.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetProductTargetAchievement(
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            string? officerId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            BaseResponse resp = _service.GetProductTargetAchievement(divisionalOfficeId, regionalOfficeId, areaOfficeId, officerId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<FieldOperationProductTargetAchievementDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<FieldOperationProductTargetAchievementDao>()
            });
        }

        [HttpGet]
        public JsonResult GetRevenueTargetAchievement(
            int? financialYearId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            BaseResponse resp = _service.GetRevenueTargetAchievement(financialYearId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<FieldOperationRevenueTargetAchievementDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<FieldOperationRevenueTargetAchievementDao>()
            });
        }

        [HttpGet]
        public JsonResult GetProductWiseOutletCoverage(
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            BaseResponse resp = _service.GetProductWiseOutletCoverage(divisionalOfficeId, regionalOfficeId, areaOfficeId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<FieldOperationProductOutletCoverageDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<FieldOperationProductOutletCoverageDao>()
            });
        }

        [HttpGet]
        public JsonResult GetCoveredNonCoveredProvider(int? programId, int? areaOfficeId, int? programOfficerId, DateTime? fromDate, DateTime? toDate, string? selectedProductKeys)
        {
            BaseResponse resp = _service.GetCoveredNonCoveredProvider(programId, areaOfficeId, programOfficerId, fromDate, toDate, selectedProductKeys);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<FieldOperationCoveredNonCoveredProviderTableDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new FieldOperationCoveredNonCoveredProviderTableDao()
            });
        }

        [HttpGet]
        public JsonResult GetProgramPOFOAreaWiseVisitedAndNonVisitedProvider(int? programId, int? areaOfficeId, DateTime? fromDate, DateTime? toDate)
        {
            BaseResponse resp = _service.GetProgramPOFOAreaWiseVisitedAndNonVisitedProvider(programId, areaOfficeId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<FieldOperationCoveredNonCoveredProviderDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<FieldOperationCoveredNonCoveredProviderDao>()
            });
        }

        [HttpGet]
        public JsonResult GetFcLarcVisitNonVisitAnalysis(DateTime? fromDate, DateTime? toDate)
        {
            BaseResponse resp = _service.GetFcLarcVisitNonVisitAnalysis(fromDate, toDate);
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
        public JsonResult GetBasicRefresherTrainingCount(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            BaseResponse resp = _service.GetBasicRefresherTrainingCount(programId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<FieldOperationBasicRefresherTrainingCountDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new FieldOperationBasicRefresherTrainingCountDao()
            });
        }

        [HttpGet]
        public JsonResult GetMaaSamabeshSummary(int? areaOfficeId, int? financialYearId, DateTime? fromDate, DateTime? toDate)
        {
            BaseResponse resp = _service.GetMaaSamabeshSummary(areaOfficeId, financialYearId, fromDate, toDate);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<FieldOperationMaaSamabeshSummaryDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new FieldOperationMaaSamabeshSummaryDao()
            });
        }
    }
}
