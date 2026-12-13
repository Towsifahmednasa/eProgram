using EPROGRAM.BLL.Interfaces.ProviderLocationTracking;
using EPROGRAM.BLL.Services.ProviderLocationTracking;
using EPROGRAM.DAL.Repositories.ProviderLocationTracking;
using EPROGRAM.DAO.Entities.ProviderLocationTracking;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderLocationTrackingController : Controller
    {
        private readonly IProviderLocationTrackingService _service;

        public ProviderLocationTrackingController()
        {
            _service = new ProviderLocationTrackingService(new ProviderLocationTrackingRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("ProviderLocationTrackingPage");
        }

        [HttpGet]
        public IActionResult ProviderLocationTrackingPage()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetTracking(string programIds)
        {
            BaseResponse resp = _service.GetTracking(programIds);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProviderLocationTrackingDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProviderLocationTrackingDao>() });
        }

        [HttpGet]
        public JsonResult GetProgramDropdown()
        {
            BaseResponse resp = _service.GetProgramDDL();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProgramDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProgramDDLDao>() });
        }
    }
}
