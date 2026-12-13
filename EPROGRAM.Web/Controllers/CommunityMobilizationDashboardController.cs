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
    public class CommunityMobilizationDashboardController : Controller
    {
        private readonly ICommunityMobilizationDashboardService _service;

        public CommunityMobilizationDashboardController()
        {
            _service = new CommunityMobilizationDashboardService(new CommunityMobilizationDashboardRepository());
        }

        [HttpGet]
        public IActionResult CommunityMobilizationDashboard()
        {
            return View("~/Views/CommunityMobilizationDashboard/CommunityMobilizationDashboard.cshtml");
        }

        [HttpGet]
        public JsonResult GetCommunityMobilizationDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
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

            var s = resp as SuccessResponse<CommunityMobilizationDashboardDataDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new CommunityMobilizationDashboardDataDao()
            });
        }
    }
}
