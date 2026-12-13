using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Services.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderGroupController : Controller
    {
        private readonly IProviderGroupService _service;

        public ProviderGroupController()
        {
            var repo = new ProviderGroupRepository();
            _service = new ProviderGroupService(repo);
        }

        // -------- Views --------
        [HttpGet]
        public IActionResult Index() => RedirectToAction(nameof(ProviderGroupList));

        [HttpGet]
        public IActionResult ProviderGroupList() => View();

        [HttpGet]
        public IActionResult ProviderGroupEntry(int? id)
        {
            ViewBag.ProviderGroupId = id ?? 0;
            return View();
        }

        // -------- APIs --------
        [HttpGet]
        public JsonResult GetAll(bool onlyActive = false)
        {
            BaseResponse resp = _service.GetAll(onlyActive);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProviderGroupDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProviderGroupDao>() });
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            BaseResponse resp = _service.GetById(id);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<ProviderGroupDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult Save([FromBody] ProviderGroupDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.Save(model, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }

        /// <summary>
        /// NEW: Smart delete like Designation.
        /// - No program mapping -> HARD DELETE
        /// - Program mapping exists & all inactive -> SOFT (inactivate master)
        /// - Any active mapping -> BLOCK
        /// Returns { success, message, errors, data:{ Mode="HARD|SOFT|BLOCK" } } on success.
        /// </summary>
        [HttpPost]
        public JsonResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.Delete(id, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors,
                data = (resp as SuccessResponse<object>)?.Data
            });
        }

        /// <summary>
        /// Legacy: kept for older UI calls. Prefer calling Delete().
        /// </summary>
        [HttpPost]
        public JsonResult SoftDelete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.SoftDelete(id, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }
    }
}
