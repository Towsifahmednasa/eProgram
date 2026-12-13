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
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderReportController : Controller
    {
        private readonly IProviderReportService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProviderReport";
        private const string MenuActionName = "ProviderReportList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ProviderReportController()
        {
            _service = new ProviderReportService(new ProviderReportRepository());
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
            return View("ProviderReportList");
        }

        [HttpGet]
        public IActionResult ProviderReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetList(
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

            BaseResponse resp = _service.GetList(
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
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_service.GetProgramDDL(loginUserId));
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

            return Json(_service.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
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

            return Json(_service.GetPermittedDropdowns(loginUserId));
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

            return Json(_service.GetProgramProviderReportDDL());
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

            return Json(_service.GetUserProviderReportDDL());
        }
    }
}
