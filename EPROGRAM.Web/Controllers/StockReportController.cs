using EPROGRAM.BLL.Interfaces.Stock;
using EPROGRAM.BLL.Services.Stock;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAL.Repositories.Stock;
using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.DAO.Entities.StockIn;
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
    public class StockReportController : Controller
    {
        private readonly IStockReport _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";

        private sealed class MenuPermission
        {
            public bool CanView { get; set; } = true;
        }

        public StockReportController()
        {
            var repo = new StockReportRepository();
            _service = new StockReportService(repo);
        }

        private MenuPermission GetMenuPermission(int? loginUserId, string actionName)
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
                        new SqlParameter("@ControllerName", "StockReport"),
                        new SqlParameter("@ActionName", actionName)
                    });

                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    permission.CanView = row.Table.Columns.Contains("CanView") && Convert.ToBoolean(row["CanView"]);
                }
                else
                {
                    permission.CanView = true;
                }
            }
            catch
            {
                permission.CanView = true;
            }
            finally
            {
                db.SqlConnectionClose();
            }

            return permission;
        }

        // ==========================================
        // 1. Current Stock Report
        // ==========================================
        [HttpGet]
        public IActionResult CurrentStockReport()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId, nameof(CurrentStockReport));
            if (!permission.CanView)
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.Title = "Current Stock Report";
            return View();
        }

        [HttpPost]
        public JsonResult GetCurrentStockReportData([FromBody] CurrentStockReportFilterDao filter)
        {
            filter ??= new CurrentStockReportFilterDao();
            BaseResponse resp = _service.GetCurrentStockReport(filter);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<CurrentStockReportDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<CurrentStockReportDao>() });
        }

        [HttpGet]
        public IActionResult CurrentStockSummaryReport()
        {
            return RedirectToAction("CurrentStockSummaryReport", "CurrentStockSummary");
        }

        // ==========================================
        // 2. PO / FO Allocation Report
        // ==========================================
        [HttpGet]
        public IActionResult PoFoAllocationReport()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId, nameof(PoFoAllocationReport));
            if (!permission.CanView)
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.Title = "PO / FO Allocation Report";
            return View();
        }

        [HttpPost]
        public JsonResult GetPoFoAllocationReportData([FromBody] PoFoAllocationReportFilterDao filter)
        {
            filter ??= new PoFoAllocationReportFilterDao();
            BaseResponse resp = _service.GetPoFoAllocationReport(filter);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<PoFoAllocationReportDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<PoFoAllocationReportDao>() });
        }

        [HttpGet]
        public IActionResult PoFoAllocationSummaryReport()
        {
            return RedirectToAction("PoFoAllocationSummaryReport", "PoFoAllocationSummary");
        }

        // ==========================================
        // Dropdowns
        // ==========================================
        [HttpGet]
        public JsonResult GetAreaOfficeDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var data = new ProviderMasterRepository().GetPermittedDropdowns(loginUserId).AreaOffices;
            return Json(new { success = true, data });
        }

        [HttpGet]
        public JsonResult GetProductCategoryDDL()
        {
            BaseResponse resp = _service.GetProductCategoryDDL();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message });

            var s = resp as SuccessResponse<List<ProductCategoryDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProductCategoryDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetProductDDL()
        {
            BaseResponse resp = _service.GetProductDDL();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message });

            var s = resp as SuccessResponse<List<ProductDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProductDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetFieldForceDDL(int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            BaseResponse resp = _service.GetFieldForceDDL(areaOfficeId, loginUserId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message });

            var s = resp as SuccessResponse<List<FieldForceUserDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<FieldForceUserDao>() });
        }
    }
}
