using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

using EPROGRAM.BLL.Interfaces.Office;
using EPROGRAM.BLL.Services.Office;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using EPROGRAM.DAO.Entities.Office.EPROGRAM.DAO.Entities.Office;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class RegionalOfficeController : Controller
    {
        private readonly IRegionalOfficeService _service;
        private readonly DivisionalOfficeRepository _divisionalRepo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "RegionalOffice";
        private const string MenuActionName = "RegionalOfficeList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public RegionalOfficeController()
        {
            var regionalRepo = new RegionalOfficeRepository();
            _divisionalRepo = new DivisionalOfficeRepository();
            var areaRepo = new AreaOfficeRepository();

            _service = new RegionalOfficeService(regionalRepo, _divisionalRepo, areaRepo);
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
        public IActionResult Index() { 
            return RedirectToAction(nameof(RegionalOfficeList)); 
        }


        [HttpGet] 
        public IActionResult RegionalOfficeList() { 
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View(); 
        }

        [HttpGet]
        public IActionResult RegionalOfficeEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(RegionalOfficeList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(RegionalOfficeList));
            }

            ViewBag.RegionalOfficeId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetDivisionalDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (loginUserId != 31) {
                var permission = GetMenuPermission(loginUserId);
                if (!permission.CanView)
                {
                    return Json(new { success = false, message = "You do not have view permission." });
                }

            }

            try
            {
                var list = _divisionalRepo.GetAll()
                    .Where(x => x.IsActive)
                    .ToList();
                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load divisional offices.",
                    errors = new[] { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetByDivisional(int divisionalOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (loginUserId !=31) {
                var permission = GetMenuPermission(loginUserId);
                if (!permission.CanView)
                {
                    return Json(new { success = false, message = "You do not have view permission." });
                }
            }
            

            BaseResponse resp = _service.GetByDivisional(divisionalOfficeId);

            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<RegionalOfficeDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<RegionalOfficeDao>() });
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetAll();

            if (!resp.Success)
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });

            var s = resp as SuccessResponse<List<RegionalOfficeDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<RegionalOfficeDao>()
            });
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetById(id);

            if (!resp.Success)
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });

            var s = resp as SuccessResponse<RegionalOfficeDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

       

        [HttpPost]
        public JsonResult Save(int regionalOfficeId, int divisionalOfficeId, string regionalOfficeName, bool isActive)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var permission = GetMenuPermission(userId);
            bool isEdit = regionalOfficeId > 0;
            if (isEdit && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            var model = new RegionalOfficeDao
            {
                RegionalOfficeId = regionalOfficeId,
                DivisionalOfficeId = divisionalOfficeId,
                RegionalOfficeName = regionalOfficeName,
                IsActive = isActive,
                EntryBy = userId.Value,
                UpdateBy = userId.Value
            };

            BaseResponse resp = _service.Save(model, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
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
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            BaseResponse resp = _service.Delete(id, userId.Value);

            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }

    }
}
