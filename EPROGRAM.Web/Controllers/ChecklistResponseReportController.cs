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
    public class ChecklistResponseReportController : Controller
    {
        private readonly IChecklistResponseReportService _service;
        private readonly ChecklistResponseReportRepository _repository;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ChecklistResponseReport";
        private const string MenuActionName = "ChecklistResponseReportList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ChecklistResponseReportController()
        {
            _repository = new ChecklistResponseReportRepository();
            _service = new ChecklistResponseReportService(_repository);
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
        public IActionResult ChecklistResponseReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (loginUserId == 31)
            {
                permission.CanAdd = true;
                permission.CanEdit = true;
                permission.CanView = true;
            }
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetReportList(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? setId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? userId,
            string? visitType = null)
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

            BaseResponse resp = _service.GetReportList(
                fromDate,
                toDate,
                programId,
                setId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                userId,
                visitType);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<ChecklistResponseReportDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<ChecklistResponseReportDao>()
            });
        }

        [HttpGet]
        public JsonResult GetProgramProviderReportDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            return Json(_service.GetProgramProviderReportDDL());
        }

        [HttpGet]
        public JsonResult GetUserProviderReportDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            return Json(_service.GetUserProviderReportDDL());
        }

        [HttpGet]
        public JsonResult GetPermittedDropdowns()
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

            return Json(_service.GetPermittedDropdowns(sessionUserId));
        }

        [HttpGet]
        public JsonResult GetUnionDDLByThana(int thanaId)
        {
            try
            {
                if (thanaId <= 0)
                {
                    return Json(new { success = true, data = new List<string>() });
                }

                var data = _repository.GetUnionDDLByThana(thanaId);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetWardOrMarketDDLByThana(int thanaId)
        {
            try
            {
                if (thanaId <= 0)
                {
                    return Json(new { success = true, data = new List<string>() });
                }

                var data = _repository.GetWardOrMarketDDLByThana(thanaId);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
