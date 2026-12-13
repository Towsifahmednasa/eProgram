using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.TrainingTarget;
using EPROGRAM.BLL.Services.TrainingTarget;
using EPROGRAM.DAL.Repositories.TrainingTarget;
using EPROGRAM.DAO.Entities.TrainingTarget;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.ProjectionTarget;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class TrainingTargetController : Controller
    {
        private readonly ITrainingTarget _service;

        public TrainingTargetController()
        {
            var repo = new TrainingTargetRepository();
            _service = new TrainingTargetService(repo);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(TrainingTargetList));
        }

        [HttpGet]
        public IActionResult TrainingTargetList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult TrainingTargetEntry(int? id)
        {
            ViewBag.TrainingTargetMasterId = id;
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
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            BaseResponse resp = _service.GetProgramDDL(loginUserId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProgramDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProgramDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetAreaOfficeDDL()
        {
            BaseResponse resp = _service.GetAreaOfficeDDL();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<AreaOfficeDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<AreaOfficeDao>() });
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            BaseResponse resp = _service.GetAll();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<TrainingTargetListDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<TrainingTargetListDao>() });
        }

        [HttpGet]
        public JsonResult GetByIdWithDetails(int id)
        {
            BaseResponse resp = _service.GetByIdWithDetails(id);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<TrainingTargetDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult SaveWithDetails([FromBody] TrainingTargetDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.SaveWithDetails(model, userId.Value);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<TrainingTargetDao>;
            int id = s?.Data?.TrainingTargetMasterId ?? model.TrainingTargetMasterId;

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
