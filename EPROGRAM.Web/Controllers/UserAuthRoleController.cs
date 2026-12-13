using EPROGRAM.BLL.Interfaces.Auth;
using EPROGRAM.BLL.Services.Auth;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class UserAuthRoleController : Controller
    {
        private readonly IUserAuthRoleService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "UserAuthRole";
        private const string MenuActionName = "UserAuthRoleList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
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
        public UserAuthRoleController()
        {
            _service = new UserAuthRoleService(new UserAuthRoleRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("UserAuthRoleList");
        }

        [HttpGet]
        public IActionResult UserAuthRoleList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult UserAuthRoleEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            ViewBag.RoleId = id;
            return View();
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            BaseResponse resp = _service.GetAll();

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<UserAuthRoleDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<UserAuthRoleDao>()
            });
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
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

            var s = resp as SuccessResponse<UserAuthRoleDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpPost]
        public JsonResult Save(int roleId, string roleName)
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

            var model = new UserAuthRoleDao
            {
                RoleId = roleId,
                RoleName = roleName
            };

            BaseResponse resp = _service.Save(model, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }
    }
}
