using EPROGRAM.BLL.Interfaces.StockIn;
using EPROGRAM.BLL.Services.StockIn;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.StockIn;
using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class StockInApprovalController : Controller
    {
        private readonly IStockInApprovalService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "StockInApproval";
        private const string MenuActionName = "StockInApprovalList";

        public StockInApprovalController()
        {
            var repo = new StockInApprovalRepository();
            _service = new StockInApprovalService(repo);
        }

        private (bool CanAdd, bool CanEdit, bool CanView) GetMenuPermission(int? loginUserId)
        {
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return (false, false, false);

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                var dt = db.GetDataTable(
                    PermissionSpName,
                    new List<SqlParameter>
                    {
                        new SqlParameter("@LoginUserId", loginUserId.Value),
                        new SqlParameter("@ControllerName", MenuControllerName),
                        new SqlParameter("@ActionName", MenuActionName)
                    });

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    bool canAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                    bool canEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                    bool canView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                    return (canAdd, canEdit, canView);
                }

                // Fallback to StockIn permissions if StockInApproval specific permission is not explicitly created
                var dtFallback = db.GetDataTable(
                    PermissionSpName,
                    new List<SqlParameter>
                    {
                        new SqlParameter("@LoginUserId", loginUserId.Value),
                        new SqlParameter("@ControllerName", "StockIn"),
                        new SqlParameter("@ActionName", "StockInList")
                    });

                if (dtFallback != null && dtFallback.Rows.Count > 0)
                {
                    DataRow row = dtFallback.Rows[0];
                    bool canAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                    bool canEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                    bool canView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                    return (canAdd, canEdit, canView);
                }

                return (true, true, true);
            }
            catch
            {
                return (true, true, true);
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(StockInApprovalList));
        }

        [HttpGet]
        public IActionResult StockInApprovalList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var (canAdd, canEdit, canView) = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = canAdd;
            ViewBag.CanEdit = canEdit;
            ViewBag.CanView = canView;
            return View();
        }

        [HttpGet]
        public JsonResult GetPendingList(int? status)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.GetPendingList(status);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<StockInApprovalQueueItemDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<StockInApprovalQueueItemDao>() });
        }

        [HttpGet]
        public JsonResult GetDetails(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.GetDetails(id);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<StockInApprovalDetailsResponseDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult Approve([FromBody] StockInApprovalActionRequest model)
        {
            if (model == null || model.StockMasterId <= 0)
                return Json(new { success = false, message = "Invalid request payload." });

            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var (canAdd, canEdit, canView) = GetMenuPermission(loginUserId);
            if (!canEdit)
                return Json(new { success = false, message = "You do not have approval permission." });

            BaseResponse resp = _service.ProcessAction(model.StockMasterId, loginUserId.Value, "Approve", model.Remarks);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            return Json(new { success = true, message = resp.Message });
        }

        [HttpPost]
        public JsonResult Reject([FromBody] StockInApprovalActionRequest model)
        {
            if (model == null || model.StockMasterId <= 0)
                return Json(new { success = false, message = "Invalid request payload." });

            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var (canAdd, canEdit, canView) = GetMenuPermission(loginUserId);
            if (!canEdit)
                return Json(new { success = false, message = "You do not have reject permission." });

            if (string.IsNullOrWhiteSpace(model.Remarks))
                return Json(new { success = false, message = "Remarks are mandatory when rejecting a stock in." });

            BaseResponse resp = _service.ProcessAction(model.StockMasterId, loginUserId.Value, "Reject", model.Remarks);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            return Json(new { success = true, message = resp.Message });
        }
    }
}
