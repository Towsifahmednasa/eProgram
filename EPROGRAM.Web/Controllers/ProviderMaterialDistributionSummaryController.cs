using EPROGRAM.BLL.Interfaces.ProviderMaterialDistribution;
using EPROGRAM.BLL.Services.ProviderMaterialDistribution;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAL.Repositories.ProviderMaterialDistribution;
using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.DAO.Entities.ProviderMaterialDistribution;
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
    public class ProviderMaterialDistributionSummaryController : Controller
    {
        private readonly IProviderMaterialDistributionReportService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";

        private sealed class MenuPermission
        {
            public bool CanView { get; set; } = true;
        }

        public ProviderMaterialDistributionSummaryController()
        {
            var repo = new ProviderMaterialDistributionReportRepository();
            _service = new ProviderMaterialDistributionReportService(repo);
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
                        new SqlParameter("@ControllerName", "ProviderMaterialDistributionSummary"),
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

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ProviderMaterialDistributionSummaryReport));
        }

        // ==========================================
        // 2. Provider Material Distribution Summary Report
        // ==========================================
        [HttpGet]
        public IActionResult ProviderMaterialDistributionSummaryReport()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId, nameof(ProviderMaterialDistributionSummaryReport));
            if (!permission.CanView)
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.Title = "Provider Material Distribution Summary Report";
            return View();
        }

        [HttpPost]
        public JsonResult GetProviderMaterialDistributionSummaryReportData([FromBody] ProviderMaterialDistributionSummaryReportFilterDao filter)
        {
            filter ??= new ProviderMaterialDistributionSummaryReportFilterDao();
            BaseResponse resp = _service.GetSummaryReport(filter);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProviderMaterialDistributionSummaryReportDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProviderMaterialDistributionSummaryReportDao>() });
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
        public JsonResult GetFieldForceDDL(int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            BaseResponse resp = _service.GetFieldForceDDL(areaOfficeId, loginUserId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message });

            var s = resp as SuccessResponse<List<FieldForceUserDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<FieldForceUserDao>() });
        }

        [HttpGet]
        public JsonResult GetProviderDDL(int? areaOfficeId, int? fieldForceUserId)
        {
            BaseResponse resp = _service.GetProviderDDL(areaOfficeId, fieldForceUserId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message });

            var s = resp as SuccessResponse<List<ProviderDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProviderDDLDao>() });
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
    }
}
