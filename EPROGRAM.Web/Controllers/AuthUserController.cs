using EPROGRAM.BLL.Interfaces.Auth;
using EPROGRAM.BLL.Services.Auth;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class AuthUserController : Controller
    {
        private readonly IAuthUserService _service;


        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "AuthUser";
        private const string MenuActionName = "UserList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public AuthUserController()
        {
            var userRepo = new EPROGRAM.DAL.Repositories.Auth.AuthUserRepository();
            _service = new AuthUserService(userRepo);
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

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("UserList");
        }

        [HttpGet]
        public IActionResult UserList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult UserEntry(int? id)
        {
            ViewBag.UserId = id;
            ViewBag.CanSeeSuperAdmin = IsLoggedInUserSuperAdmin();
            return View();
        }

        [HttpGet]
        public JsonResult GetSupervisorLookup()
        {
            BaseResponse resp = _service.GetAll(activeStatus: true);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<AuthUserDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<AuthUserDao>()
            });
        }

        [HttpGet]
        public JsonResult GetProgramDDL()
        {
            BaseResponse resp = _service.GetProgramDDL();
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<ProgramDDLDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<ProgramDDLDao>()
            });
        }

        [HttpGet]
        public JsonResult GetUserRoleDDL()
        {
            BaseResponse resp = _service.GetUserRoleDDL();
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<AuthRoleDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<AuthRoleDao>()
            });
        }

        [HttpGet]
        public JsonResult GetAll(
            int? areaOfficeId = null,
            int? regionalOfficeId = null,
            int? divisionalOfficeId = null,
            bool? activeStatus = null,
            int? programId = null)
        {
            BaseResponse resp = _service.GetAll(areaOfficeId, regionalOfficeId, divisionalOfficeId, activeStatus, programId);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<AuthUserDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<AuthUserDao>()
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

            var s = resp as SuccessResponse<AuthUserDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpPost]
        public JsonResult Save([FromBody] AuthUserDao model)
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

            // Non-super-admin user cannot set/update IsSuperAdmin.
            if (!IsLoggedInUserSuperAdmin())
            {
                model.IsSuperAdmin = false;
            }

            BaseResponse resp = _service.Save(model, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }

        private bool IsLoggedInUserSuperAdmin()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return false;
            }

            BaseResponse resp = _service.GetById(loginUserId.Value);
            if (!resp.Success)
            {
                return false;
            }

            var s = resp as SuccessResponse<AuthUserDao>;
            return s?.Data?.IsSuperAdmin == true;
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
