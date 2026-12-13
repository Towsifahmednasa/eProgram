using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.ProgramProductsSalesReport;
using EPROGRAM.BLL.Services.ProgramProductsSalesReport;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.ProgramProductsSalesReport;
using EPROGRAM.DAO.Entities.ProgramProductsSalesReport;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ProgramProductsSalesReportController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProgramProductsSalesReport";
        private const string MenuActionName = "ProgramProductsSalesReportList";
        private readonly IProgramProductsSalesReport _service;

        public ProgramProductsSalesReportController()
        {
            _service = new ProgramProductsSalesReportService(new ProgramProductsSalesReportRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ProgramProductsSalesReportList));
        }

        [HttpGet]
        public IActionResult ProgramProductsSalesReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetList(
            DateTime? fromDate,
            DateTime? toDate,
            string? office,
            string? productList,
            string? searchText,
            int pageNumber = 1,
            int pageSize = 10,
            bool isExport = false)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!GetMenuPermission(loginUserId).CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            var filter = new ProgramProductsSalesReportFilterDao
            {
                FromDate = fromDate,
                ToDate = toDate,
                Office = office ?? string.Empty,
                ProductList = productList ?? string.Empty,
                SearchText = searchText ?? string.Empty,
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsExport = isExport
            };

            var response = _service.GetReport(filter);
            return Json(response);
        }

        [HttpGet]
        public JsonResult GetOffices()
        {
            return Json(_service.GetOffices());
        }

        [HttpGet]
        public JsonResult GetProducts()
        {
            return Json(_service.GetProducts());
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
