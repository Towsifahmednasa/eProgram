using EPROGRAM.BLL.Interfaces.UserTracking;
using EPROGRAM.BLL.Services.UserTracking;
using EPROGRAM.DAL.Repositories.UserTracking;
using EPROGRAM.DAO.Entities.UserTracking;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class UserTrackingController : Controller
    {
        private readonly IUserTrackingService _service;

        public UserTrackingController()
        {
            _service = new UserTrackingService(new UserTrackingRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("MapingWiseUserTracking");
        }

        [HttpGet]
        public IActionResult MapingWiseUserTracking()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetTracking(int userId, DateTime trackDate)
        {
            BaseResponse resp = _service.GetTracking(userId, trackDate);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<UserTrackingDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<UserTrackingDao>() });
        }
    }
}
