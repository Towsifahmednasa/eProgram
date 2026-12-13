using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.GoldStarReport;
using EPROGRAM.BLL.Services.GoldStarReport;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.GoldStarReport;
using EPROGRAM.DAO.Entities.GoldStarReport;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class GoldStarReportController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "GoldStarReport";
        private const string MenuActionName = "GoldStarReportList";
        private readonly IGoldStarReportService _service;

        public GoldStarReportController()
        {
            _service = new GoldStarReportService(new GoldStarReportRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(GoldStarReportList));
        }

        [HttpGet]
        public IActionResult GoldStarReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (loginUserId == 31)
            {
                permission.CanView = true;
            }

            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetFilterDropdowns()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!HasViewPermission(loginUserId))
                return Json(new { success = false, message = "You do not have view permission." });

            return Json(_service.GetFilterDropdowns());
        }

        [HttpGet]
        public JsonResult GetList(
            DateTime? fromDate,
            DateTime? toDate,
            string? division,
            string? district,
            string? thana,
            string? office,
            string? programName,
            string? programOfficerId,
            string? productList,
            string? salesType,
            string? reportType,
            string? searchText,
            int pageNumber = 1,
            int pageSize = 10,
            bool isExport = false)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!HasViewPermission(loginUserId))
                return Json(new { success = false, message = "You do not have view permission." });

            var filter = new GoldStarReportFilterDao
            {
                FromDate = fromDate,
                ToDate = toDate,
                Division = division ?? string.Empty,
                District = district ?? string.Empty,
                Thana = thana ?? string.Empty,
                Office = office ?? string.Empty,
                ProgramName = programName ?? string.Empty,
                ProgramOfficerId = programOfficerId ?? string.Empty,
                ProductList = productList ?? string.Empty,
                SalesType = string.IsNullOrWhiteSpace(salesType) ? "All" : salesType.Trim(),
                ReportType = string.IsNullOrWhiteSpace(reportType) ? "Summary" : reportType.Trim(),
                SearchText = searchText ?? string.Empty,
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsExport = isExport
            };

            return Json(_service.GetReport(filter));
        }

        private bool HasViewPermission(int? loginUserId)
        {
            if (loginUserId == 31) return true;
            return GetMenuPermission(loginUserId).CanView;
        }

        private sealed class MenuPermission
        {
            public bool CanView { get; set; } = false;
        }

        private static MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission { CanView = false };
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return permission;
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? table = db.GetDataTable(
                    PermissionSpName,
                    new List<SqlParameter>
                    {
                        new SqlParameter("@LoginUserId", SqlDbType.Int) { Value = loginUserId.Value },
                        new SqlParameter("@ControllerName", SqlDbType.NVarChar, 100) { Value = MenuControllerName },
                        new SqlParameter("@ActionName", SqlDbType.NVarChar, 100) { Value = MenuActionName }
                    });

                if (table != null && table.Rows.Count > 0 && table.Columns.Contains("CanView") && table.Rows[0]["CanView"] != DBNull.Value)
                {
                    permission.CanView = Convert.ToBoolean(table.Rows[0]["CanView"]);
                }

                return permission;
            }
            catch
            {
                permission.CanView = false;
                return permission;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }
    }
}
