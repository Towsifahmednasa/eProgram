using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderTransferController : Controller
    {
        private readonly IProviderTransferService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProviderTransfer";
        private const string MenuActionName = "ProviderTransferEntry";

        public ProviderTransferController()
        {
            var repo = new ProviderTransferRepository();
            var userRepo = new AuthUserRepository();
            _service = new ProviderTransferService(repo, userRepo);
        }

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        private MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission();
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return permission;

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                var dt = db.GetDataTable(PermissionSpName, new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", loginUserId.Value),
                    new SqlParameter("@ControllerName", MenuControllerName),
                    new SqlParameter("@ActionName", MenuActionName)
                });

                if (dt == null || dt.Rows.Count == 0)
                    return permission;

                var row = dt.Rows[0];
                permission.CanAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                permission.CanEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                permission.CanView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                return permission;
            }
            catch
            {
                return permission;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }

        [HttpGet]
        public IActionResult ProviderTransferEntry()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View("ProviderTransferEntry");
        }

        [HttpGet]
        public JsonResult GetUserLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetUserLookup();
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });
            }

            var s = resp as SuccessResponse<List<AuthUserDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<AuthUserDao>() });
        }

        [HttpGet]
        public JsonResult GetPermittedDropdowns()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            var repo = new ProviderMasterRepository();
            var data = repo.GetPermittedDropdowns(loginUserId);
            return Json(new { success = true, data = data });
        }

        [HttpGet]
        public JsonResult GetByFromUser(int userId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetProvidersByUser(userId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });
            }

            var s = resp as SuccessResponse<List<ProviderTransferRowDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProviderTransferRowDao>() });
        }

        [HttpGet]
        public IActionResult DownloadProviderTransferFormat()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(ProviderTransferEntry));
            }

            const string csv = "ProviderCode\r\n";
            return File(
                Encoding.UTF8.GetBytes(csv),
                "text/csv",
                "ProviderTransferFormat.csv"
            );
        }

        public sealed class ProviderTransferRequest
        {
            public int FromUserId { get; set; }
            public int ToUserId { get; set; }
            public int ProgramId { get; set; }
            public List<int> ProviderIds { get; set; } = new();
        }

        [HttpPost]
        public JsonResult Transfer([FromBody] ProviderTransferRequest req)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanEdit && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have permission." });

            if (req == null)
                return Json(new { success = false, message = "Invalid request." });

            BaseResponse resp = _service.TransferProviders(
                req.FromUserId,
                req.ToUserId,
                req.ProviderIds,
                userId.Value);

            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }
    }
}

