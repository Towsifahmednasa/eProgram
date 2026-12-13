using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.BLL.Interfaces.Office;
using EPROGRAM.BLL.Services.Office;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class OfficeWiseDistrictThanaController : Controller
    {
        private readonly IOfficeWiseDistrictThana _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "OfficeWiseDistrictThana";
        private const string MenuActionName = "OfficeWiseDistrictThanaList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public OfficeWiseDistrictThanaController()
        {
            var masterRepo = new AreaOfficeWiseDistrictThanaMasterRepository();
            var detailRepo = new AreaOfficeWiseDistrictThanaDetailRepository();
            _service = new OfficeWiseDistrictThanaService(masterRepo, detailRepo);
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
            return RedirectToAction(nameof(OfficeWiseDistrictThanaList));
        }

        [HttpGet]
        public IActionResult OfficeWiseDistrictThanaEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(OfficeWiseDistrictThanaList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(OfficeWiseDistrictThanaList));
            }

            ViewBag.MasterId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult OfficeWiseDistrictThanaList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetAll(bool onlyActive = false)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetAll(onlyActive);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<AreaOfficeWiseDistrictThanaMasterDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<AreaOfficeWiseDistrictThanaMasterDao>()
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
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<AreaOfficeWiseDistrictThanaMasterDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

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
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<AreaOfficeWiseDistrictThanaMasterDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpPost]
        public JsonResult SaveWithDetails([FromBody] AreaOfficeWiseDistrictThanaMasterDao model)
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
            bool isEdit = (model?.AreaOfficeWiseDistrictThanaMasterId ?? 0) > 0;
            if (isEdit && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            BaseResponse resp = _service.SaveWithDetails(model, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }

        public class DistrictThanaMappingRequest
        {
            public int AreaOfficeWiseDistrictThanaMasterId { get; set; }
            public int AreaOfficeId { get; set; }
            public int GeoDivisionId { get; set; }
            public int DivisionalOfficeId { get; set; }
            public int RegionalOfficeId { get; set; }

            public List<int> DistrictIds { get; set; } = new();
            public List<int> ThanaIds { get; set; } = new();
        }

        [HttpPost]
        public JsonResult SaveDistrictThanaMapping([FromBody] DistrictThanaMappingRequest req)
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
            bool isEditPermissionMode = (req?.AreaOfficeWiseDistrictThanaMasterId ?? 0) > 0;
            if (isEditPermissionMode && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEditPermissionMode && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            if (req == null)
            {
                return Json(new { success = false, message = "Invalid request payload." });
            }

            int masterId = req.AreaOfficeWiseDistrictThanaMasterId;

            if (req.DivisionalOfficeId <= 0 ||
                req.RegionalOfficeId <= 0 ||
                req.AreaOfficeId <= 0 ||
                req.GeoDivisionId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Divisional, Regional, Area office and Division are required."
                });
            }

            var master = new AreaOfficeWiseDistrictThanaMasterDao
            {
                AreaOfficeWiseDistrictThanaMasterId = masterId,
                DivisionalOfficeId = req.DivisionalOfficeId,
                RegionalOfficeId = req.RegionalOfficeId,
                AreaOfficeId = req.AreaOfficeId,
                GeoDivisionId = req.GeoDivisionId
            };

            master.Details = new List<AreaOfficeWiseDistrictThanaDetailDao>();

            foreach (var tId in req.ThanaIds)
            {
                if (tId <= 0) continue;
                master.Details.Add(new AreaOfficeWiseDistrictThanaDetailDao
                {
                    AreaOfficeWiseDistrictThanaMasterId = masterId,
                    DistrictId = null,
                    ThanaId = tId
                });
            }

            BaseResponse resp = _service.SaveWithDetails(master, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }

        [HttpPost]
        public JsonResult SoftDelete(int id)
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

            BaseResponse resp = _service.SoftDelete(id, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }
    }
}
