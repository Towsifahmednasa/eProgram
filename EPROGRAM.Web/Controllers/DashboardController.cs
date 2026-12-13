using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.BLL.Services.Dashboard;
using EPROGRAM.DAL.Repositories.Dashboard;
using EPROGRAM.DAO.Entities.Dashboard;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class DashboardController : Controller
    {
        private readonly IFieldForceDashboardService _service;

        public DashboardController()
        {
            _service = new FieldForceDashboardService(new FieldForceDashboardRepository());
        }

        [HttpGet]
        public IActionResult FieldForceDashboard()
        {
            return View();
        }

        [HttpGet]
        public IActionResult UnderDevelopment()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetProviderVisitCounts()
        {
            BaseResponse resp = _service.GetProviderVisitCounts();
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<FieldForceDashboardListDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<FieldForceDashboardListDao>()
            });
        }

        [HttpGet]
        public JsonResult GetTeleJiggashaDashboardData()
        {
            BaseResponse resp = _service.GetTeleJiggashaDashboardData();
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<TeleJiggashaDashboardDataDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new TeleJiggashaDashboardDataDao()
            });
        }
    }
}
