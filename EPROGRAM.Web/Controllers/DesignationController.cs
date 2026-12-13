using EPROGRAM.BLL.Interfaces.HRM;
using EPROGRAM.BLL.Services.HRM;
using EPROGRAM.DAL.Repositories.HRM;
using EPROGRAM.DAO.Entities.HRM;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class DesignationController : Controller
    {
        private readonly IDesignationService _service;


        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "Designation";
        private const string MenuActionName = "DesignationList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public DesignationController()
        {
            var repo = new DesignationRepository();
            _service = new DesignationService(repo);
        }

        private MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission();
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return permission;
            }

            var db = new EPROGRAM.DAL.DataAccess.DataAccessManager();
            try
            {
                db.SqlConnectionOpen(EPROGRAM.DAL.DataAccess.DataBase.CSTL_ERP_DB);

                var dt = db.GetDataTable(
                    PermissionSpName,
                    new List<System.Data.SqlClient.SqlParameter>
                    {
                        new System.Data.SqlClient.SqlParameter("@LoginUserId", loginUserId.Value),
                        new System.Data.SqlClient.SqlParameter("@ControllerName", MenuControllerName),
                        new System.Data.SqlClient.SqlParameter("@ActionName", MenuActionName)
                    });

                if (dt == null || dt.Rows.Count == 0)
                {
                    return permission;
                }

                var row = dt.Rows[0];
                permission.CanAdd = row["CanAdd"] != System.DBNull.Value && System.Convert.ToBoolean(row["CanAdd"]);
                permission.CanEdit = row["CanEdit"] != System.DBNull.Value && System.Convert.ToBoolean(row["CanEdit"]);
                permission.CanView = row["CanView"] != System.DBNull.Value && System.Convert.ToBoolean(row["CanView"]);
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

        // -------- Views --------
        [HttpGet]
        public IActionResult Index() => RedirectToAction(nameof(DesignationList));

        [HttpGet]
        public IActionResult DesignationList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult DesignationEntry(int? id)
        {
            ViewBag.DesignationId = id;
            return View();
        }

        // -------- APIs --------
        [HttpGet]
        public JsonResult GetAll(bool onlyActive = false)
        {
            BaseResponse resp = _service.GetAll(onlyActive);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<DesignationDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<DesignationDao>() });
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            BaseResponse resp = _service.GetById(id);
            if (!resp.Success)
                return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<DesignationDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult Save([FromBody] DesignationDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.Save(model, userId.Value);
            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }

        /// <summary>
        /// NEW: Smart delete like Divisional Office.
        /// - No users -> HARD DELETE
        /// - Users exist & all inactive -> SOFT DELETE (inactivate)
        /// - Any active user -> BLOCK with clear message
        /// Returns { success, message, errors, data:{ Mode="hard|soft|block" } } on success.
        /// </summary>
        [HttpPost]
        public JsonResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.Delete(id, userId.Value);
            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors,
                // service returns an anonymous { Mode = ... } on success
                data = (resp as SuccessResponse<object>)?.Data
            });
        }

        /// <summary>
        /// Legacy: kept for older UI calls. Prefer calling Delete().
        /// </summary>
        [HttpPost]
        public JsonResult SoftDelete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            BaseResponse resp = _service.SoftDelete(id, userId.Value);
            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }
    }
}
