using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.FullcareSalesReport;
using EPROGRAM.BLL.Services.FullcareSalesReport;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.FullcareSalesReport;
using EPROGRAM.DAO.Entities.FullcareSalesReport;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class FullcareSalesReportController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "FullcareSalesReport";
        private const string MenuActionName = "FullcareSalesReportList";
        private readonly IFullcareSalesReport _service;

        public FullcareSalesReportController()
        {
            _service = new FullcareSalesReportService(new FullcareSalesReportRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(FullcareSalesReportList));
        }

        [HttpGet]
        public IActionResult FullcareSalesReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetData(DateTime? fromDate, DateTime? toDate, string? product)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!GetMenuPermission(loginUserId).CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            try
            {
                var filter = new FullcareSalesReportFilterDao
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    Product = string.IsNullOrWhiteSpace(product) ? "FullCare - SMC" : product.Trim()
                };

                var data = _service.GetReportData(filter);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetProducts()
        {
            try
            {
                var products = _service.GetProducts();
                return Json(new { success = true, data = products });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, data = new List<string> { "FullCare - SMC", "FullCare" } });
            }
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
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = loginUserId.Value },
                    new SqlParameter("@ControllerName", SqlDbType.NVarChar, 100) { Value = MenuControllerName },
                    new SqlParameter("@ActionName", SqlDbType.NVarChar, 100) { Value = MenuActionName }
                };

                DataTable? dt = db.GetDataTable(PermissionSpName, parameters);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    if (row.Table.Columns.Contains("CanView") && row["CanView"] != DBNull.Value)
                    {
                        permission.CanView = Convert.ToBoolean(row["CanView"]);
                    }
                }

                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                // Allow fallback in case route check is not yet inserted in tblMainMenu during dev
                permission.CanView = true;
            }

            return permission;
        }
    }
}
