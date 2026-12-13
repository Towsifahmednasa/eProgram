using EPROGRAM.BLL.Interfaces.Training;
using EPROGRAM.BLL.Services.Training;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.Training;
using EPROGRAM.DAO.Entities.Auth;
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
    public class TrainingTeamController : Controller
    {
        private readonly ITrainingTeamService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "TrainingTeam";
        private const string MenuActionName = "TrainingTeamList";

        TrainingTeamMasterRepository trainingTeamMasterRepository = new TrainingTeamMasterRepository();

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public TrainingTeamController()
        {
            var masterRepo = new TrainingTeamMasterRepository();
            var detailRepo = new TrainingTeamDetailRepository();
            var userRepo = new AuthUserRepository();
            _service = new TrainingTeamService(masterRepo, detailRepo, userRepo);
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
        public IActionResult TrainingTeamList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult TrainingTeamEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(TrainingTeamList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(TrainingTeamList));
            }

            ViewBag.TrainingTeamMasterId = id;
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
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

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

            var s = resp as SuccessResponse<List<DAO.Entities.Training.TrainingTeamMasterDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<DAO.Entities.Training.TrainingTeamMasterDao>()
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

            BaseResponse resp = _service.GetByIdWithMembers(id);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<DAO.Entities.Training.TrainingTeamMasterDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpGet]
        public JsonResult GetEmployeeLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetEmployeeLookup();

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

        [HttpPost]
        public JsonResult Save([FromBody] DAO.Entities.Training.TrainingTeamMasterDao model)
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
            bool isEdit = model.TrainingTeamMasterId > 0;
            if (isEdit && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            bool isNew = model.TrainingTeamMasterId == 0;

            BaseResponse resp = _service.SaveWithMembers(model, userId.Value);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<DAO.Entities.Training.TrainingTeamMasterDao>;
            return Json(new
            {
                success = true,
                message = resp.Message ?? (isNew
                    ? "Training team created successfully."
                    : "Training team updated successfully."),
                id = s?.Data?.TrainingTeamMasterId ?? model.TrainingTeamMasterId
            });
        }

    }
}
