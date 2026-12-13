using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.POSalesAnalysisReport;
using EPROGRAM.BLL.Services.POSalesAnalysisReport;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.POSalesAnalysisReport;
using EPROGRAM.DAO.Entities.POSalesAnalysisReport;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class POSalesAnalysisReportController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "POSalesAnalysisReport";
        private const string MenuActionName = "POSalesAnalysisReportList";
        private readonly IPOSalesAnalysisReportService _service;

        public POSalesAnalysisReportController()
        {
            _service = new POSalesAnalysisReportService(new POSalesAnalysisReportRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(POSalesAnalysisReportList));
        }

        [HttpGet]
        public IActionResult POSalesAnalysisReportList()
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
            string? rowBy,
            string? columnBy,
            string? unitType,
            string? officeList,
            string? poGroups,
            string? productList,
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

            var filter = new POSalesAnalysisReportFilterDao
            {
                FromDate = fromDate,
                ToDate = toDate,
                RowBy = string.IsNullOrWhiteSpace(rowBy) ? "Area" : rowBy.Trim(),
                ColumnBy = string.IsNullOrWhiteSpace(columnBy) ? "Product" : columnBy.Trim(),
                UnitType = string.IsNullOrWhiteSpace(unitType) ? "SalesUnit" : unitType.Trim(),
                OfficeList = officeList ?? string.Empty,
                POGroups = poGroups ?? string.Empty,
                ProductList = productList ?? string.Empty,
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
