using EPROGRAM.BLL.Interfaces.ProviderTracking;
using EPROGRAM.BLL.Services.ProviderTracking;
using EPROGRAM.DAL.Repositories.ProviderTracking;
using EPROGRAM.DAO.Entities.ProviderTracking;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderTrackingController : Controller
    {
        private readonly IProviderTrackingService _service;

        public ProviderTrackingController()
        {
            _service = new ProviderTrackingService(new ProviderTrackingRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("ProviderTrackingPage");
        }

        [HttpGet]
        public IActionResult ProviderTrackingPage()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetTracking(string programIds)
        {
            BaseResponse resp = _service.GetTracking(programIds);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProviderTrackingDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProviderTrackingDao>() });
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
