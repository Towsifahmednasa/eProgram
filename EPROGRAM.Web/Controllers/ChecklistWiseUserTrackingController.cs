using EPROGRAM.BLL.Interfaces.ChecklistWiseUserTracking;
using EPROGRAM.BLL.Services.ChecklistWiseUserTracking;
using EPROGRAM.DAL.Repositories.ChecklistWiseUserTracking;
using EPROGRAM.DAO.Entities.ChecklistWiseUserTracking;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ChecklistWiseUserTrackingController : Controller
    {
        private readonly IChecklistWiseUserTrackingService _service;

        public ChecklistWiseUserTrackingController()
        {
            _service = new ChecklistWiseUserTrackingService(new ChecklistWiseUserTrackingRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("ChecklistWiseUserTrackingPage");
        }

        [HttpGet]
        public IActionResult ChecklistWiseUserTrackingPage()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetTracking(int userId, DateTime fromDate, DateTime toDate)
        {
            BaseResponse resp = _service.GetTracking(userId, fromDate, toDate);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ChecklistWiseUserTrackingDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ChecklistWiseUserTrackingDao>() });
        }
    }
}
