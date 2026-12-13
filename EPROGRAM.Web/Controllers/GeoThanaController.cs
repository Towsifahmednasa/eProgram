using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

using EPROGRAM.BLL.Interfaces.Geo;
using EPROGRAM.BLL.Services.Geo;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class GeoThanaController : Controller
    {
        private readonly IGeoThana _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "GeoThana";
        private const string MenuActionName = "GeoThanaList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public GeoThanaController()
        {
            // GeoThanaService(GeoThanaRepository, GeoDistrictRepository, GeoDivisionRepository)
            var thanaRepo = new GeoThanaRepository();
            var districtRepo = new GeoDistrictRepository();
            var divisionRepo = new GeoDivisionRepository();

            _service = new GeoThanaService(thanaRepo, districtRepo, divisionRepo);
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

        // ---------- DEFAULT: /GeoThana -> List page ----------
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(GeoThanaList));
        }

        [HttpGet]
        public IActionResult GeoThanaList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        // ---------- Entry page: /GeoThana/GeoThanaEntry/{id?} ----------
        [HttpGet]
        public IActionResult GeoThanaEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(GeoThanaList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(GeoThanaList));
            }

            ViewBag.ThanaId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        // ==================== CRUD JSON ====================

        // ---- Get all thana (for list page) ----
        [HttpGet]
        public JsonResult GetAll()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanEdit)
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

            var s = resp as SuccessResponse<List<GeoThanaDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<GeoThanaDao>()
            });
        }

        //[HttpGet]
        //public JsonResult GetThanaDDL()
        //{
        //    BaseResponse resp = _service.GetThanaDDL();

        //    if (!resp.Success)
        //        return Json(new
        //        {
        //            success = false,
        //            message = resp.Message,
        //            errors = resp.Errors
        //        });

        //    var s = resp as SuccessResponse<List<GeoThanaDao>>;
        //    return Json(new
        //    {
        //        success = true,
        //        data = s?.Data ?? new List<GeoThanaDao>()
        //    });
        //}

        [HttpGet]
        public JsonResult GetByAreaOffice(int areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetByAreaOffice(areaOfficeId);

            if (!resp.Success)
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });

            var s = resp as SuccessResponse<List<GeoThanaDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<GeoThanaDao>()
            });
        }

        // ---- Get single thana by Id (for edit) ----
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

            var s = resp as SuccessResponse<GeoThanaDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        // ---- Get all thana by District (dropdown / other uses) ----
        [HttpGet]
        public JsonResult GetByDistrict(int districtId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (loginUserId != 31) {
                var permission = GetMenuPermission(loginUserId);
                if (!permission.CanView)
                {
                    return Json(new { success = false, message = "You do not have view permission." });
                }
            }
            

            BaseResponse resp = _service.GetByDistrict(districtId);

            if (!resp.Success)
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });

            var s = resp as SuccessResponse<List<GeoThanaDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<GeoThanaDao>()
            });
        }

        // ---- Insert / Update ----
        [HttpPost]
        public JsonResult Save(
            int thanaId,
            int districtId,
            string thanaName,
            bool isActive,
            bool isCityCorporation,
            bool isPourosova,
            bool isGeneralThana)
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
            bool isEdit = thanaId > 0;
            if (isEdit && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            var model = new GeoThanaDao
            {
                ThanaId = thanaId,
                DistrictId = districtId,
                ThanaName = thanaName,
                IsActive = isActive,
                IsCityCorporation = isCityCorporation,
                IsPourosova = isPourosova,
                IsGeneralThana = isGeneralThana,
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

        // ---- Delete / Inactivate ----
        [HttpPost]
        public JsonResult Delete(int id)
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
            if (!permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            BaseResponse resp = _service.Delete(id, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }
    }
}
