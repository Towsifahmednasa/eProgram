using EPROGRAM.BLL.Interfaces.Attendance;
using EPROGRAM.BLL.Services.Attendance;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Attendance;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Attendance;
using EPROGRAM.DAO.Entities.Auth;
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
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "Attendance";
        private const string MenuActionName = "AttendanceList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public AttendanceController()
        {
            var attendanceRepo = new AttendanceRepository();
            var userRepo = new AuthUserRepository();
            _service = new AttendanceService(attendanceRepo, userRepo);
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
            return RedirectToAction("AttendanceList");
        }

        [HttpGet]
        public IActionResult AttendanceList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetAttendanceList(
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? programId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetAttendanceList(
                userId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                fromDate,
                toDate,
                divisionId,
                districtId,
                thanaId,
                loginUserId,
                programId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<AttendanceListDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<AttendanceListDao>() });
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
        public JsonResult GetApprovalStatusDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetApprovalStatusDropdown();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<EPROGRAM.DAO.Entities.Attendance.ApprovalStatusDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<EPROGRAM.DAO.Entities.Attendance.ApprovalStatusDao>() });
        }
    }
}
