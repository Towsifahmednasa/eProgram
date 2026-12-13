using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.BLL.Interfaces.Stock;
using EPROGRAM.BLL.Services.Stock;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAL.Repositories.Stock;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class StockPoFoWiseAllocationController : Controller
    {
        private readonly IStockPoFoWiseAllocation _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "StockPoFoWiseAllocation";
        private const string MenuActionName = "StockPoFOWiseAllocationEntry";
        private const string MenuActionList = "StockPoFOWiseAllocationList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public StockPoFoWiseAllocationController()
        {
            var repo = new StockPoFoWiseAllocationRepository();
            _service = new StockPoFoWiseAllocationService(repo);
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

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    permission.CanAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                    permission.CanEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                    permission.CanView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                }

                // If not found by Entry action, try List action
                if (!permission.CanAdd && !permission.CanEdit && !permission.CanView)
                {
                    var dtList = db.GetDataTable(
                        PermissionSpName,
                        new List<SqlParameter>
                        {
                            new SqlParameter("@LoginUserId", loginUserId.Value),
                            new SqlParameter("@ControllerName", MenuControllerName),
                            new SqlParameter("@ActionName", MenuActionList)
                        });

                    if (dtList != null && dtList.Rows.Count > 0)
                    {
                        DataRow row = dtList.Rows[0];
                        permission.CanAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                        permission.CanEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                        permission.CanView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                    }
                }

                // If no specific menu permission row found yet for new menu, inherit from StockAllocation
                if (!permission.CanAdd && !permission.CanEdit && !permission.CanView)
                {
                    var dtFallback = db.GetDataTable(
                        PermissionSpName,
                        new List<SqlParameter>
                        {
                            new SqlParameter("@LoginUserId", loginUserId.Value),
                            new SqlParameter("@ControllerName", "StockAllocation"),
                            new SqlParameter("@ActionName", "StockAllocationList")
                        });

                    if (dtFallback != null && dtFallback.Rows.Count > 0)
                    {
                        DataRow row = dtFallback.Rows[0];
                        permission.CanAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                        permission.CanEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                        permission.CanView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                    }
                    else
                    {
                        // Default to granted for authenticated user
                        permission.CanAdd = true;
                        permission.CanEdit = true;
                        permission.CanView = true;
                    }
                }

                return permission;
            }
            catch
            {
                permission.CanAdd = true;
                permission.CanEdit = true;
                permission.CanView = true;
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
            return View("StockPoFOWiseAllocationList");
        }

        [HttpGet]
        public IActionResult StockPoFOWiseAllocationList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult StockPoFOWiseAllocationEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(StockPoFOWiseAllocationList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(StockPoFOWiseAllocationList));
            }

            ViewBag.PoFoAssignMasterId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            BaseResponse resp = _service.GetAll();
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<StockPoFoWiseAllocationDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<StockPoFoWiseAllocationDao>() });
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

            var s = resp as SuccessResponse<StockPoFoWiseAllocationDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpGet]
        public JsonResult GetAreaOfficeDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have view permission." });

            var data = new ProviderMasterRepository().GetPermittedDropdowns(loginUserId).AreaOffices;
            return Json(new { success = true, data });
        }

        [HttpGet]
        public JsonResult GetFieldForceDDL(int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetFieldForceDDL(areaOfficeId, loginUserId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<FieldForceUserDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<FieldForceUserDao>() });
        }

        [HttpGet]
        public JsonResult GetAreaOfficeProductsWithCurrentStock(int areaOfficeId, int poFoAssignMasterId = 0)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetAreaOfficeProductsWithCurrentStock(areaOfficeId, poFoAssignMasterId);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<StockPoFoWiseAllocationDetailDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<StockPoFoWiseAllocationDetailDao>() });
        }

        [HttpPost]
        public JsonResult SaveWithDetails([FromBody] StockPoFoWiseAllocationDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            bool isNew = model.PoFoAssignMasterId == 0;
            if (!isNew && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            if (isNew && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            BaseResponse resp = _service.SaveWithDetails(model, userId.Value);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<StockPoFoWiseAllocationDao>;
            int id = s?.Data?.PoFoAssignMasterId ?? model.PoFoAssignMasterId;

            return Json(new
            {
                success = true,
                message = resp.Message,
                id,
                isNew
            });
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
