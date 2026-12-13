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
    public class POWiseVisitSummaryController : Controller
    {
        private readonly IPOWiseVisitSummaryService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "POWiseVisitSummary";
        private const string MenuActionName = "POWiseVisitSummaryReport";
        private const string FallbackControllerName = "ChecklistResponseReport";
        private const string FallbackActionName = "ChecklistResponseReportList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public POWiseVisitSummaryController()
        {
            _service = new POWiseVisitSummaryService(new POWiseVisitSummaryRepository());
        }

        [HttpGet]
        public IActionResult POWiseVisitSummaryReport()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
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
        public JsonResult GetVisitSummary(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId)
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

            BaseResponse resp = _service.GetVisitSummary(
                fromDate,
                toDate,
                programId,
                userId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                sessionUserId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<POWiseVisitSummaryDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<POWiseVisitSummaryDao>()
            });
        }
        [HttpGet]
        public JsonResult GetProviderPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId)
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
            BaseResponse resp = _service.GetProviderPopupList(
                programShortName,
                poCode,
                fromDate,
                toDate,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                sessionUserId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }
            var s = resp as SuccessResponse<List<POWiseVisitSummaryPopupDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<POWiseVisitSummaryPopupDao>()
            });
        }

        [HttpGet]
        public JsonResult GetProviderVisitedPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId)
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

            BaseResponse resp = _service.GetProviderVisitedPopupList(
                programShortName,
                poCode,
                fromDate,
                toDate,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                sessionUserId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<POWiseVisitSummaryPopupDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<POWiseVisitSummaryPopupDao>()
            });
        }

        [HttpGet]
        public JsonResult GetVisitPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId)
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

            BaseResponse resp = _service.GetVisitPopupList(
                programShortName,
                poCode,
                fromDate,
                toDate,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                sessionUserId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<POWiseVisitSummaryPopupDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<POWiseVisitSummaryPopupDao>()
            });
        }

        [HttpGet]
        public JsonResult GetRepeatedVisitPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId)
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

            BaseResponse resp = _service.GetRepeatedVisitPopupList(
                programShortName,
                poCode,
                fromDate,
                toDate,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                sessionUserId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<POWiseVisitSummaryPopupDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<POWiseVisitSummaryPopupDao>()
            });
        }

        [HttpGet]
        public JsonResult GetNonVisitedPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId)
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

            BaseResponse resp = _service.GetNonVisitedPopupList(
                programShortName,
                poCode,
                fromDate,
                toDate,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                sessionUserId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<POWiseVisitSummaryPopupDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<POWiseVisitSummaryPopupDao>()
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

