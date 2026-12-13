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
    public class ProviderDropoutApprovalController : Controller
    {
        private readonly IProviderDropoutApprovalService _service;

        public ProviderDropoutApprovalController()
        {
            _service = new ProviderDropoutApprovalService(new ProviderDropoutApprovalRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ProviderDropoutApprovalList));
        }

        [HttpGet]
        public IActionResult ProviderDropoutApprovalList()
        {
            return View("~/Views/ApprovalManagement/ProviderDropoutApprovalList.cshtml");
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

            var success = response as SuccessResponse<ProviderDropoutApprovalQueuePageDao>;
            return Json(new
            {
                success = true,
                data = success?.Data ?? new ProviderDropoutApprovalQueuePageDao()
            });
        }

        [HttpPost]
        public JsonResult Approve([FromBody] ProviderDropoutApprovalActionRequest model)
        {
            if (model == null || model.DropoutRequestId <= 0)
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.ProcessApprovalAction(
                model.DropoutRequestId,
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
                message = response.Message ?? "Provider dropout request approved successfully."
            });
        }

        [HttpPost]
        public JsonResult Reject([FromBody] ProviderDropoutApprovalActionRequest model)
        {
            if (model == null || model.DropoutRequestId <= 0)
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            BaseResponse response = _service.ProcessApprovalAction(
                model.DropoutRequestId,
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
                message = response.Message ?? "Provider dropout request returned successfully."
            });
        }

        public class ProviderDropoutApprovalActionRequest
        {
            public int DropoutRequestId { get; set; }
            public string? Remarks { get; set; }
        }
    }
}
