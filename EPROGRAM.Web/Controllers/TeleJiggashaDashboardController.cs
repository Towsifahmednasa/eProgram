using System;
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
    public class TeleJiggashaDashboardController : Controller
    {
        private readonly ITeleJiggashaDashboardService _service;

        public TeleJiggashaDashboardController()
        {
            _service = new TeleJiggashaDashboardService(new TeleJiggashaDashboardRepository());
        }

        [HttpGet]
        public IActionResult TeleJiggashaDashboard()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetDashboardData(DateTime? fromDate, DateTime? toDate)
        {
            BaseResponse resp = _service.GetDashboardData(fromDate, toDate);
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
