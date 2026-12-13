using EPROGRAM.BLL.Interfaces.ApprovalManagement;
using EPROGRAM.BLL.Services.ApprovalManagement;
using EPROGRAM.DAL.Repositories.ApprovalManagement;
using EPROGRAM.DAO.Entities.ApprovalManagement;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class TrainingApprovalController : Controller
    {
        private readonly ITrainingApprovalService _service;

        public TrainingApprovalController()
        {
            _service = new TrainingApprovalService(new TrainingApprovalRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(TrainingApprovalList));
        }

        [HttpGet]
        public IActionResult TrainingApprovalList()
        {
            return View("~/Views/ApprovalManagement/TrainingApprovalList.cshtml");
        }

        [HttpGet]
        public JsonResult GetApprovalQueue()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.GetApprovalQueue(userId.Value);
            if (!response.Success)
            {
                return Json(new
                {
                    success = false,
                    message = response.Message,
                    errors = response.Errors
                });
            }

            var success = response as SuccessResponse<TrainingApprovalQueuePageDao>;
            return Json(new
            {
                success = true,
                data = success?.Data ?? new TrainingApprovalQueuePageDao()
            });
        }

        [HttpGet]
        public JsonResult GetApprovalParticipants(int trainingParticipantRequestId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            if (trainingParticipantRequestId <= 0)
            {
                return Json(new { success = false, message = "Invalid request ID." });
            }

            BaseResponse response = _service.GetApprovalParticipants(trainingParticipantRequestId);
            if (!response.Success)
            {
                return Json(new
                {
                    success = false,
                    message = response.Message,
                    errors = response.Errors
                });
            }

            var success = response as SuccessResponse<System.Collections.Generic.List<TrainingApprovalParticipantRowDao>>;
            return Json(new
            {
                success = true,
                data = success?.Data ?? new System.Collections.Generic.List<TrainingApprovalParticipantRowDao>()
            });
        }

        [HttpPost]
        public JsonResult Approve([FromBody] TrainingApprovalActionRequest model)
        {
            if (model == null || model.TrainingParticipantRequestId <= 0)
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.ProcessApprovalAction(
                model.TrainingParticipantRequestId,
                userId.Value,
                "Approve",
                model.Remarks);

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
                message = response.Message ?? "Training request approved successfully."
            });
        }

        [HttpPost]
        public JsonResult Reject([FromBody] TrainingApprovalActionRequest model)
        {
            if (model == null || model.TrainingParticipantRequestId <= 0)
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.ProcessApprovalAction(
                model.TrainingParticipantRequestId,
                userId.Value,
                "Return",
                model.Remarks);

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
                message = response.Message ?? "Training request returned successfully."
            });
        }

        [HttpPost]
        public JsonResult Return([FromBody] TrainingApprovalActionRequest model)
        {
            return Reject(model);
        }

        public class TrainingApprovalActionRequest
        {
            public int TrainingParticipantRequestId { get; set; }
            public string? Remarks { get; set; }
        }
    }
}
