using EPROGRAM.BLL.Interfaces.ApprovalManagement;
using EPROGRAM.BLL.Interfaces.Training;
using EPROGRAM.BLL.Services.ApprovalManagement;
using EPROGRAM.BLL.Services.Training;
using EPROGRAM.DAL.Repositories.ApprovalManagement;
using EPROGRAM.DAL.Repositories.Training;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.DAO.Entities.Training;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class UserAssignProviderApprovalController : Controller
    {
        private readonly IProviderUserAssignApprovalService _service;
        private readonly ITrainingInfo _trainingService;

        public UserAssignProviderApprovalController()
        {
            _service = new ProviderUserAssignApprovalService(new ProviderUserAssignApprovalRepository());
            _trainingService = new TrainingInfoService(new TrainingInfoRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(UserAssignProviderApprovalList));
        }

        [HttpGet]
        public IActionResult UserAssignProviderApprovalList()
        {
            return View("~/Views/ApprovalManagement/UserAssignProviderApprovalList.cshtml");
        }

        // Support exact requested spelling as route alias
        [HttpGet]
        public IActionResult UserAssignProvaiderApprovalList()
        {
            return RedirectToAction(nameof(UserAssignProviderApprovalList));
        }

        [HttpGet]
        public JsonResult GetQueue(int? programId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.GetQueue(programId, userId.Value);
            if (!response.Success)
            {
                return Json(new
                {
                    success = false,
                    message = response.Message,
                    errors = response.Errors
                });
            }

            var success = response as SuccessResponse<List<ProviderUserAssignApprovalQueueRowDao>>;
            return Json(new
            {
                success = true,
                data = success?.Data ?? new List<ProviderUserAssignApprovalQueueRowDao>()
            });
        }

        [HttpGet]
        public JsonResult GetPoFoUsers(int? programId)
        {
            BaseResponse resp = _trainingService.GetPoFoUserDDL(programId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });
            }

            var s = resp as SuccessResponse<List<TrainingPoFoUserDDLDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<TrainingPoFoUserDDLDao>()
            });
        }

        [HttpPost]
        public JsonResult Approve([FromBody] ProviderUserAssignApprovalActionRequest model)
        {
            if (model == null || model.Items == null || model.Items.Count == 0)
            {
                return Json(new { success = false, message = "Please select at least one provider assignment." });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.ApproveAssignments(userId.Value, model.Items);
            if (!response.Success)
            {
                return Json(new
                {
                    success = false,
                    message = response.Message,
                    errors = response.Errors
                });
            }

            return Json(new
            {
                success = true,
                message = response.Message ?? "Provider assignments finalized successfully."
            });
        }

        [HttpPost]
        public JsonResult Reject([FromBody] ProviderUserAssignRejectRequest model)
        {
            if (model == null || model.ProviderUserAssignId <= 0)
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.RejectAssignment(userId.Value, model.ProviderUserAssignId, model.Remarks);
            if (!response.Success)
            {
                return Json(new
                {
                    success = false,
                    message = response.Message,
                    errors = response.Errors
                });
            }

            return Json(new
            {
                success = true,
                message = response.Message ?? "Provider assignment rejected successfully."
            });
        }
    }
}
