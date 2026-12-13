using EPROGRAM.BLL.Interfaces.Leave;
using EPROGRAM.BLL.Services.Leave;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Leave;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Leave;
using EPROGRAM.DAO.Entities.ProgramManagement;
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
    public class LeaveController : Controller
    {
        private readonly ILeaveService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "Leave";
        private const string MenuActionName = "LeaveList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public LeaveController()
        {
            _service = new LeaveService(new LeaveRepository());
        }

        private MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission();
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return permission;
            }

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

                if (dt == null || dt.Rows.Count == 0)
                {
                    return permission;
                }

                DataRow row = dt.Rows[0];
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
        public IActionResult Index()
        {
            return RedirectToAction("LeaveList");
        }

        [HttpGet]
        public IActionResult LeaveList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetLeaveList(int? userId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, int? programId, int? divisionId, int? districtId, int? thanaId, DateTime? fromDate, DateTime? toDate, string? approvalStatus)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetLeaveList(userId, divisionalOfficeId, regionalOfficeId, areaOfficeId, programId, divisionId, districtId, thanaId, fromDate, toDate, approvalStatus);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<LeaveListDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<LeaveListDao>() });
        }

        [HttpGet]
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetProgramDDL(loginUserId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProgramDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProgramDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetUserDropdown(int? programId, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var users = new ProviderMasterRepository().GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId);
            return Json(new { success = true, data = users });
        }

        [HttpGet]
        public JsonResult GetPermittedDropdowns()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var data = new ProviderMasterRepository().GetPermittedDropdowns(loginUserId);
            return Json(new { success = true, data });
        }
    }
}
