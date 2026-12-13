using EPROGRAM.BLL.Interfaces.NewProjectionTarget;
using EPROGRAM.BLL.Services.NewProjectionTarget;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAL.Repositories.NewProjectionTarget;
using EPROGRAM.DAO.Entities.NewProjectionTarget;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.ProjectionTarget;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class NewProjectionTargetController : Controller
    {
        private readonly INewProjectionTarget _service;

        public NewProjectionTargetController()
        {
            var repo = new NewProjectionTargetRepository();
            _service = new NewProjectionTargetService(repo);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(NewProjectionTargetList));
        }

        [HttpGet]
        public IActionResult NewProjectionTargetList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult NewProjectionTargetEntry(int? id)
        {
            ViewBag.ProjectionTargetMasterId = id;
            return View();
        }

        [HttpGet]
        public JsonResult GetFinancialYearDDL()
        {
            BaseResponse resp = _service.GetFinancialYearDDL();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<FinancialYearDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<FinancialYearDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetProductDDL()
        {
            BaseResponse resp = _service.GetProductDDL();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProjectionProductDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProjectionProductDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetAreaOfficeDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var data = new ProviderMasterRepository().GetPermittedDropdowns(loginUserId).AreaOffices;
            return Json(new { success = true, data });
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            BaseResponse resp = _service.GetAll();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<NewProjectionTargetListDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<NewProjectionTargetListDao>() });
        }

        [HttpGet]
        public JsonResult GetByIdWithDetails(int id)
        {
            BaseResponse resp = _service.GetByIdWithDetails(id);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<NewProjectionTargetDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult SaveWithDetails([FromBody] NewProjectionTargetDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.SaveWithDetails(model, userId.Value);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<NewProjectionTargetDao>;
            int id = s?.Data?.ProjectionTargetMasterId ?? model.ProjectionTargetMasterId;

            return Json(new
            {
                success = true,
                message = resp.Message,
                id
            });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.Delete(id, userId.Value);
            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }
    }
}
