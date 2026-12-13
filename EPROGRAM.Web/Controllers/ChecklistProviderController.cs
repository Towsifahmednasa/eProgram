using EPROGRAM.BLL.Interfaces.ChecklistProvider;
using EPROGRAM.BLL.Services.ChecklistProvider;
using EPROGRAM.DAL.Repositories.ChecklistProvider;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.DAO.Entities.ChecklistProvider;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ChecklistProviderController : Controller
    {
        private readonly IChecklistProvider _service;

        public ChecklistProviderController()
        {
            _service = new ChecklistProviderService(new ChecklistProviderRepository());
        }

        [HttpGet]
        public IActionResult Index() => View("ChecklistProviderList");

        [HttpGet]
        public IActionResult ChecklistProviderList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ChecklistProviderSubmition(int providerId)
        {
            if (providerId <= 0)
                return RedirectToAction(nameof(ChecklistProviderList));

            ViewBag.ProviderId = providerId;
            return View();
        }

        [HttpGet]
        public JsonResult GetProviderList()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            return Json(_service.GetProviderList(userId.Value));
        }

        [HttpGet]
        public JsonResult GetSubmissionScreenData(int providerId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            return Json(_service.GetSubmissionScreenData(providerId, userId.Value));
        }

        [HttpPost]
        public JsonResult SaveSubmission([FromBody] ChecklistProviderSubmissionSaveDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            return Json(_service.SaveSubmission(model, userId.Value));
        }
    }
}
