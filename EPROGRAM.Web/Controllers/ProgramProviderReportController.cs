using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    /// <summary>
    /// Unified Controller for Program Provider Report (Provider Detail Report & Summary Report).
    /// </summary>
    [SessionAuthorize]
    public class ProgramProviderReportController : Controller
    {
        private readonly IProviderReportDetailService _detailService;
        private readonly IProviderReportSummaryService _summaryService;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProgramProviderReport";
        private const string MenuActionName = "ProgramProviderReportList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ProgramProviderReportController()
        {
            _detailService = new ProviderReportDetailService(new ProviderReportDetailRepository());
            _summaryService = new ProviderReportSummaryService(new ProviderReportSummaryRepository());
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
            return View("ProgramProviderReportList");
        }

        [HttpGet]
        public IActionResult ProgramProviderReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetDetailList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _detailService.GetList(
                programId,
                thanaId,
                districtId,
                divisionId,
                fromDate,
                toDate,
                isActive,
                userId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                loginUserId,
                pageNo,
                pageSize,
                isExport,
                searchText);

            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetSummaryList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _summaryService.GetList(
                programId,
                thanaId,
                districtId,
                divisionId,
                fromDate,
                toDate,
                isActive,
                userId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                loginUserId,
                pageNo,
                pageSize,
                isExport,
                searchText);

            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetProgramProviderReportDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_detailService.GetProgramProviderReportDDL());
        }

        [HttpGet]
        public JsonResult GetUserProviderReportDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_detailService.GetUserProviderReportDDL());
        }

        [HttpGet]
        public JsonResult GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_detailService.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
        }

        [HttpGet]
        public JsonResult GetPermittedDropdowns()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_detailService.GetPermittedDropdowns(loginUserId));
        }
    }
}

