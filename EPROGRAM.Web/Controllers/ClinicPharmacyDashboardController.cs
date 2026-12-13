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
    public class ClinicPharmacyDashboardController : Controller
    {
        private readonly IClinicPharmacyDashboardService _service;

        public ClinicPharmacyDashboardController()
        {
            _service = new ClinicPharmacyDashboardService(new ClinicPharmacyDashboardRepository());
        }

        [HttpGet]
        public IActionResult ClinicPharmacyDashboard()
        {
            return View("~/Views/ClinicPharmacyDashboard/ClinicPharmacyDashboard.cshtml");
        }

        [HttpGet]
        public JsonResult GetClinicPharmacyDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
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

            var s = resp as SuccessResponse<ClinicPharmacyDashboardDataDao>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new ClinicPharmacyDashboardDataDao()
            });
        }
    }
}
