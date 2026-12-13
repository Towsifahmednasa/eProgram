using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProgramWiseProviderTaggingController : Controller
    {
        private readonly IProgramWiseProviderService _service;
        private readonly ProviderMasterRepository _providerRepo;
        private readonly AuthUserRepository _authRepo;
        private readonly WorkingWithOtherGroupRepository _workingWithOtherGroupRepo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProgramWiseProviderTagging";
        private const string MenuActionName = "ProgramWiseProviderTaggingList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ProgramWiseProviderTaggingController()
        {
            var masterRepo = new ProgramWiseProviderMasterRepository();
            var detailRepo = new ProgramWiseProviderDetailRepository();
            _providerRepo = new ProviderMasterRepository();
            _authRepo = new AuthUserRepository();
            _workingWithOtherGroupRepo = new WorkingWithOtherGroupRepository();
            _service = new ProgramWiseProviderService(masterRepo, detailRepo, _providerRepo);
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
            return RedirectToAction(nameof(ProgramWiseProviderTaggingList));
        }

        [HttpGet]
        public IActionResult ProgramWiseProviderTaggingList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult ProgramWiseProviderTaggingEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(ProgramWiseProviderTaggingList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(ProgramWiseProviderTaggingList));
            }

            ViewBag.ProgramWiseProviderMasterId = id;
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

            var s = resp as SuccessResponse<List<ProgramWiseProviderMasterDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<ProgramWiseProviderMasterDao>()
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

            BaseResponse resp = _service.GetByIdWithProviders(id);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<ProgramWiseProviderMasterDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpGet]
        public JsonResult GetByProgramId(int programId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetByProgramIdWithProviders(programId);
            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<ProgramWiseProviderMasterDao?>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpGet]
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            try
            {
                var list = _providerRepo.GetProgramDDL(loginUserId);
                return Json(new
                {
                    success = true,
                    data = list ?? new List<ProgramDDLDao>()
                });
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load programs.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetProgramDDL_forReport()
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
                var list = _authRepo.GetProgramDDLforReport(loginUserId);
                return Json(new
                {
                    success = true,
                    data = list ?? new List<ProgramDDLDao>()
                });
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load programs.",
                    errors = new List<string> { ex.Message }
                });
            }
        }


        [HttpGet]
        public JsonResult GetSupportedProjectDDL(int programId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            try
            {
                var list = _workingWithOtherGroupRepo.GetSupportedProjectDDL(programId);
                return Json(new
                {
                    success = true,
                    data = list ?? new List<ProgramDDLDao>()
                });
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load supported projects.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetApprovedProviders(int? projectId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            try
            {
                var rows = projectId.HasValue && projectId.Value > 0
                    ? _providerRepo.GetApprovedProvidersWithCodeByProgramId(projectId.Value)
                    : new List<ApprovedProviderWithCodeDao>();

                return Json(EPROGRAM.Shared.Responses.Response.Ok(new
                {
                    Items = rows,
                    TotalCount = rows.Count
                }));
            }
            catch (System.Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to load providers.",
                    new List<string> { ex.Message }));
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] ProgramWiseProviderMasterDao model)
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
            bool isEdit = model != null && model.ProgramWiseProviderMasterId > 0;
            if (isEdit && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            BaseResponse resp = _service.SaveWithProviders(model, userId.Value);

            return Json(new
            {
                success = resp.Success,
                message = resp.Message,
                errors = resp.Errors
            });
        }
    }
}
