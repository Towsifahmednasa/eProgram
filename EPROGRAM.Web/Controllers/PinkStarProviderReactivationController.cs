using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class PinkStarProviderReactivationController : Controller
    {
        private readonly IPinkStarProviderReactivationService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "PinkStarProviderReactivation";
        private const string MenuActionName = "PinkStarProviderReactivationList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; } = true;
            public bool CanEdit { get; set; } = true;
            public bool CanView { get; set; } = true;
        }

        public PinkStarProviderReactivationController()
        {
            var repo = new PinkStarProviderReactivationRepository();
            var providerRepo = new ProviderMasterRepository();
            var areaOfficeRepo = new AreaOfficeRepository();
            _service = new PinkStarProviderReactivationService(repo, providerRepo, areaOfficeRepo);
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
                    permission.CanAdd = true;
                    permission.CanEdit = true;
                    permission.CanView = true;
                    return permission;
                }

                DataRow row = dt.Rows[0];
                permission.CanAdd = row["CanAdd"] == DBNull.Value || Convert.ToBoolean(row["CanAdd"]);
                permission.CanEdit = row["CanEdit"] == DBNull.Value || Convert.ToBoolean(row["CanEdit"]);
                permission.CanView = row["CanView"] == DBNull.Value || Convert.ToBoolean(row["CanView"]);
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
            return RedirectToAction(nameof(PinkStarProviderReactivationList));
        }

        [HttpGet]
        public IActionResult PinkStarProviderReactivationList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetInactiveList(int? areaOfficeId, int? districtId, int? thanaId, string? searchTerm)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetInactiveList(areaOfficeId, districtId, thanaId, searchTerm);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });
            }

            var s = resp as SuccessResponse<List<PinkStarInactiveProviderRowDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<PinkStarInactiveProviderRowDao>() });
        }

        [HttpGet]
        public JsonResult GetFilterDropdowns()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            BaseResponse resp = _service.GetFilterDropdowns(loginUserId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });
            }

            var s = resp as SuccessResponse<ProviderEnrollmentDropdownDao>;
            return Json(new { success = true, data = s?.Data ?? new ProviderEnrollmentDropdownDao() });
        }

        [HttpPost]
        public JsonResult Reactivate([FromBody] PinkStarProviderReactivationRequestDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var permission = GetMenuPermission(userId);
            if (!permission.CanEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have permission to reactivate providers." });
            }

            if (model == null || model.ProviderId <= 0)
            {
                return Json(new { success = false, message = "Provider is required." });
            }

            if (model.ReactivationDate == default)
            {
                model.ReactivationDate = DateTime.Now;
            }

            BaseResponse resp = _service.Reactivate(model, userId.Value);
            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }

        [HttpGet]
        public JsonResult GetReactivationHistory(int? providerId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetReactivationHistory(providerId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });
            }

            var s = resp as SuccessResponse<List<PinkStarProviderReactivationLogDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<PinkStarProviderReactivationLogDao>() });
        }
    }
}
