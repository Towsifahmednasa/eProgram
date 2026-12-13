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
    public class MarketingDashboardController : Controller
    {
        private readonly IMarketingDashboardService _service;

        public MarketingDashboardController()
        {
            _service = new MarketingDashboardService(new MarketingDashboardRepository());
        }

        [HttpGet]
        public IActionResult MarketingOperationDashboard()
        {
            return View("~/Views/MarketingOperationDashboard/MarketingOperationDashboard.cshtml");
        }

        [HttpGet]
        public JsonResult GetMarketingDashboardData(string? productCode, DateTime? dateFrom, DateTime? dateTo, string? salesTargetUnitMode)
        {
            BaseResponse resp = _service.GetDashboardData(productCode, dateFrom, dateTo, salesTargetUnitMode);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<MarketingOperationDashboardDataDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new MarketingOperationDashboardDataDao()
            });
        }
    }
}
