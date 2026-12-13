using EPROGRAM.BLL.Interfaces.StockIn;
using EPROGRAM.BLL.Services.StockIn;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAL.Repositories.StockIn;
using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class StockInController : Controller
    {
        private readonly IStockIn _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "StockIn";
        private const string MenuActionName = "StockInList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public StockInController()
        {
            var repo = new StockInRepository();
            _service = new StockInService(repo);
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
            return View("StockInList");
        }

        [HttpGet]
        public IActionResult StockInList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult StockInEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(StockInList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(StockInList));
            }

            ViewBag.StockMasterId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetAreaOfficeDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            var data = new ProviderMasterRepository().GetPermittedDropdowns(loginUserId).AreaOffices;
            return Json(new { success = true, data });
        }

        [HttpGet]
        public JsonResult GetProductDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetProductDDL();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProductDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProductDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetAll();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<StockInDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<StockInDao>() });
        }

        [HttpGet]
        public JsonResult GetByIdWithDetails(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetByIdWithDetails(id);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<StockInDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult SaveWithDetails([FromBody] StockInDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            bool isNew = model.StockMasterId == 0;
            if (!isNew && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            if (isNew && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            var errors = new List<string>();
            if (model.AreaOfficeId <= 0) errors.Add("Area Office is required.");
            if (string.IsNullOrWhiteSpace(model.ChallanNo)) errors.Add("Challan No is required.");
            if (model.ChallanDate == null && model.StockInDate == null) errors.Add("Challan Date is required.");
            if (model.StockInDate == null && model.ChallanDate != null) model.StockInDate = model.ChallanDate;

            var details = (model.Details ?? new List<StockInDetailDao>())
                .Where(d => d.ProductId > 0 || d.Qty > 0)
                .ToList();

            if (details.Count == 0 || !details.Any(d => d.ProductId > 0 && d.Qty > 0))
                errors.Add("Please add at least one product with Qty.");

            foreach (var d in details)
            {
                if (d.ProductId <= 0) errors.Add("Product is required.");
                if (d.Qty <= 0) errors.Add("Qty must be greater than 0.");
            }

            errors = errors.Distinct().ToList();
            if (errors.Count > 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Validation failed.",
                    errors
                });
            }

            try
            {
                var repo = new StockInRepository();
                int id = repo.SaveWithDetails(model, userId.Value);

                return Json(new
                {
                    success = true,
                    message = isNew ? "Stock In created successfully." : "Stock In updated successfully.",
                    id
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to save stock entry.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost]
        public JsonResult SaveProductWiseAllocation([FromBody] ProductWiseStockInDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            var errors = new List<string>();
            if (model.ProductId <= 0) errors.Add("Product is required.");
            if (string.IsNullOrWhiteSpace(model.ChallanNo)) errors.Add("Challan No is required.");
            if (model.ChallanDate == null && model.StockInDate == null) errors.Add("Challan Date is required.");
            if (model.StockInDate == null && model.ChallanDate != null) model.StockInDate = model.ChallanDate;

            var validAllocations = (model.Allocations ?? new List<AreaOfficeStockAllocationDao>())
                .Where(a => a.AreaOfficeId > 0 && a.Qty > 0)
                .ToList();

            if (validAllocations.Count == 0)
                errors.Add("Please enter quantity for at least one Area Office.");

            if (errors.Count > 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Validation failed.",
                    errors
                });
            }

            try
            {
                var repo = new StockInRepository();
                bool ok = repo.SaveProductWiseAllocation(model, userId.Value);

                return Json(new
                {
                    success = ok,
                    message = ok ? "Product wise stock in created successfully." : "Failed to save stock entry."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to save stock entry.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            BaseResponse resp = _service.Delete(id, userId.Value);

            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }
    }
}
