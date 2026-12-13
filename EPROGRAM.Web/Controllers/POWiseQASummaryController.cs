using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.BLL.Services.CheckList;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.ChecklistResponse;
using EPROGRAM.DAO.Entities.ChecklistResponse;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class POWiseQASummaryController : Controller
    {
        private readonly IPOWiseQASummaryService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "POWiseQASummary";
        private const string MenuActionName = "POWiseQASummaryList";
        private const string FallbackControllerName = "ChecklistResponseReport";
        private const string FallbackActionName = "ChecklistResponseReportList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public POWiseQASummaryController()
        {
            _service = new POWiseQASummaryService(new POWiseQASummaryRepository());
        }

        [HttpGet]
        public IActionResult POWiseQASummaryList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }


        [HttpGet]
        public JsonResult GetSetDDL(int? programId)
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (!sessionUserId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var permission = GetMenuPermission(sessionUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetSetDDL(programId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<ChecklistSetDDLDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<ChecklistSetDDLDao>()
            });
        }

        [HttpGet]
        public JsonResult GetProgramWiseUsers(int? programId, int? areaOfficeId)
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (!sessionUserId.HasValue)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var permission = GetMenuPermission(sessionUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            return Json(_service.GetProgramWiseUsers(programId, areaOfficeId, sessionUserId));
        }

        [HttpGet]
        public JsonResult GetPermittedDropdowns()
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (!sessionUserId.HasValue)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var permission = GetMenuPermission(sessionUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            return Json(_service.GetPermittedDropdowns(sessionUserId));
        }

        [HttpGet]
        public JsonResult GetPivotReport(
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? programId,
            int? setId,
            int? userId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null)
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (!sessionUserId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var permission = GetMenuPermission(sessionUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetPivotReport(
                fromDate,
                toDate,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                programId,
                setId,
                userId,
                sessionUserId,
                pageNo,
                pageSize,
                isExport,
                searchText);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<Dictionary<string, object?>>>;
            var dataList = s?.Data ?? new List<Dictionary<string, object?>>();
            int total = 0;
            if (dataList.Count > 0 && dataList[0].TryGetValue("TotalCount", out var tcVal) && tcVal != null)
            {
                total = Convert.ToInt32(tcVal);
            }

            return Json(new
            {
                success = true,
                data = dataList,
                total = total
            });
        }

        private MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = GetMenuPermissionByRoute(loginUserId, MenuControllerName, MenuActionName);
            if (permission.CanAdd || permission.CanEdit || permission.CanView)
            {
                return permission;
            }

            return GetMenuPermissionByRoute(loginUserId, FallbackControllerName, FallbackActionName);
        }

        private MenuPermission GetMenuPermissionByRoute(
            int? loginUserId,
            string controllerName,
            string actionName)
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
                        new SqlParameter("@ControllerName", controllerName),
                        new SqlParameter("@ActionName", actionName)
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
    }
}
