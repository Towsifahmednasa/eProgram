using EPROGRAM.BLL.Interfaces.Product;
using EPROGRAM.BLL.Services.Product;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Product;
using EPROGRAM.DAO.Entities.Product;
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
    public class ProductController : Controller
    {
        private readonly IProduct _service;
        private readonly ProductRepository _repo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "Product";
        private const string MenuActionName = "ProductList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ProductController()
        {
            _repo = new ProductRepository();
            _service = new ProductService(_repo);
        }

        [HttpGet]
        public JsonResult CheckDuplicateAsapProductCode(string asapProductCode, int excludeId = 0)
        {
            if (string.IsNullOrWhiteSpace(asapProductCode))
                return Json(new { isDuplicate = false });

            bool isDuplicate = _repo.IsAsapProductCodeExists(asapProductCode.Trim(), excludeId);
            return Json(new { isDuplicate });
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
            return View("ProductList");
        }

        [HttpGet]
        public IActionResult ProductList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult ProductEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(ProductList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(ProductList));
            }

            ViewBag.ProductId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetAllUOM()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetAllUOM();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<object>>;
            return Json(new { success = true, data = s?.Data ?? new List<object>() });
        }

        [HttpGet]
        public JsonResult GetAllProductCategory()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetAllProductCategory();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<object>>;
            return Json(new { success = true, data = s?.Data ?? new List<object>() });
        }

        [HttpGet]
        public JsonResult GetAllProductType()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetAllProductType();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<object>>;
            return Json(new { success = true, data = s?.Data ?? new List<object>() });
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

            var s = resp as SuccessResponse<List<ProductDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProductDao>() });
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetById(id);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<ProductDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult Save(int productId, string asapProductCode, string productName, int? uomId, int? productCategoryId, int? productTypeId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            bool isEdit = productId > 0;
            if (isEdit && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            if (!isEdit && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            var model = new ProductDao
            {
                ProductId = productId,
                AsapProductCode = asapProductCode?.Trim() ?? "",
                ProductName = productName ?? "",
                UOMId = uomId,
                ProductCategoryId = productCategoryId,
                ProductTypeId = productTypeId,
                EntryBy = userId.Value,
                UpdateBy = userId.Value
            };

            BaseResponse resp = _service.Save(model, userId.Value);

            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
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

            BaseResponse resp = _service.Delete(id);
            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }
    }
}
