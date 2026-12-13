using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Auth;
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
    public class UserWiseProviderAssignController : Controller
    {
        private readonly IUserWiseProviderAssignService _service;
        private readonly ProviderMasterRepository _providerRepo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "UserWiseProviderAssign";
        private const string MenuActionName = "UserWiseProviderAssignList";
        // Temporary switch: set to true to restore provider/program conflict validation.
        private static readonly bool EnableProviderAssignmentConflictValidation = true;

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public UserWiseProviderAssignController()
        {
            var repo = new UserWiseProviderAssignRepository();
            var userRepo = new AuthUserRepository();
            _providerRepo = new ProviderMasterRepository();
            _service = new UserWiseProviderAssignService(repo, userRepo, _providerRepo);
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
            return RedirectToAction(nameof(UserWiseProviderAssignList));
        }

        [HttpGet]
        public IActionResult UserWiseProviderAssignList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            ViewBag.EnableProviderAssignmentConflictValidation = EnableProviderAssignmentConflictValidation;
            return View();
        }

        [HttpGet]
        public IActionResult UserWiseProviderAssignEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(UserWiseProviderAssignList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(UserWiseProviderAssignList));
            }

            ViewBag.UserWiseProviderAssignMasterId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            ViewBag.EnableProviderAssignmentConflictValidation = EnableProviderAssignmentConflictValidation;
            return View();
        }

        [HttpGet]
        public JsonResult GetAll(
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetAll(
                programId,
                userId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                divisionId,
                districtId,
                thanaId,
                fromDate,
                toDate,
                loginUserId);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<UserWiseProviderAssignMasterDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<UserWiseProviderAssignMasterDao>()
            });
        }

        [HttpGet]
        public JsonResult GetById(int id, int? districtId = null, int? thanaId = null, int? programId = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetByIdWithProviders(id, districtId, thanaId, programId);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<UserWiseProviderAssignMasterDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpGet]
        public JsonResult GetByIdWithDetails(int id, int? districtId = null, int? thanaId = null, int? programId = null)
        {
            return GetById(id, districtId, thanaId, programId);
        }

        [HttpGet]
        public JsonResult GetByUserId(int userId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetByUserIdWithProviders(userId);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<UserWiseProviderAssignMasterDao?>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        [HttpGet]
        public JsonResult GetUserLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetUserLookup();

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
        public JsonResult GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            BaseResponse resp = _service.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId);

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
        public JsonResult GetPermittedDropdowns()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            return Json(_service.GetPermittedDropdowns(loginUserId));
        }

        [HttpGet]
        public JsonResult GetProgramsByUserId(int userId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetProgramsByUserId(userId);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<EPROGRAM.DAO.Entities.ProgramManagement.ProgramDDLDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<EPROGRAM.DAO.Entities.ProgramManagement.ProgramDDLDao>()
            });
        }

        [HttpGet]
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            BaseResponse resp = _service.GetProgramDDL(loginUserId);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<EPROGRAM.DAO.Entities.ProgramManagement.ProgramDDLDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<EPROGRAM.DAO.Entities.ProgramManagement.ProgramDDLDao>()
            });
        }

        [HttpGet]
        public JsonResult GetAreaOfficesByUserId(int userId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse resp = _service.GetAreaOfficesByUserId(userId);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<List<EPROGRAM.DAO.Entities.Office.AreaOfficeDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<EPROGRAM.DAO.Entities.Office.AreaOfficeDao>()
            });
        }

        [HttpGet]
        public JsonResult GetApprovedProviders(int? programId, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            try
            {
                if (!programId.HasValue || programId.Value <= 0)
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Ok(new
                    {
                        Items = new List<ApprovedProviderWithCodeDao>(),
                        TotalCount = 0
                    }));
                }

                int? selectedAreaOfficeId = areaOfficeId.HasValue && areaOfficeId.Value > 0
                    ? areaOfficeId.Value
                    : null;

                var rows = _providerRepo.GetApprovedProvidersWithCodeByProgramAndAreaOffice(
                    programId.Value, selectedAreaOfficeId);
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

        [HttpGet]
        public JsonResult GetProviderAssignments(int? userId = null, int? programId = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            try
            {
                var repo = new UserWiseProviderAssignRepository();
                if (!userId.HasValue || !programId.HasValue || userId.Value <= 0 || programId.Value <= 0)
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Ok(new
                    {
                        Items = new List<UserWiseProviderAssignedProviderDao>(),
                        TotalCount = 0
                    }));
                }

                var rows = repo.GetProviderAssignments(null, userId.Value, programId.Value);

                return Json(EPROGRAM.Shared.Responses.Response.Ok(new
                {
                    Items = rows,
                    TotalCount = rows.Count
                }));
            }
            catch (System.Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to load provider assignments.",
                    new List<string> { ex.Message }));
            }
        }

        public class ProviderAssignValidationRequest
        {
            public int UserWiseProviderAssignMasterId { get; set; }
            public int UserId { get; set; }
            public int? ProgramId { get; set; }
            public List<int> ProviderIds { get; set; } = new();
            public List<UserWiseProviderAssignDetailDao> Providers { get; set; } = new();
        }

        [HttpPost]
        public JsonResult ValidateProviders([FromBody] ProviderAssignValidationRequest req)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            bool isEdit = req != null && req.UserWiseProviderAssignMasterId > 0;
            if (isEdit && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });
            if (!isEdit && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            if (req == null || req.UserId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "User is required."
                });
            }

            var providerList = (req.Providers != null && req.Providers.Count > 0)
                ? req.Providers.Where(p => p.ProviderId > 0).ToList()
                : (req.ProviderIds ?? new List<int>())
                    .Where(id => id > 0)
                    .Distinct()
                    .Select(id => new UserWiseProviderAssignDetailDao { ProviderId = id, ProgramId = req.ProgramId })
                    .ToList();

            if (providerList.Count == 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Please add at least one provider."
                });
            }

            try
            {
                var repo = new UserWiseProviderAssignRepository();
                int masterId = req.UserWiseProviderAssignMasterId;
                if (masterId == 0 && req.UserId > 0)
                {
                    var existing = repo.GetByUserId(req.UserId);
                    if (existing != null && existing.UserWiseProviderAssignMasterId > 0)
                        masterId = existing.UserWiseProviderAssignMasterId;
                }

                var assigned = new List<UserWiseProviderAssignedProviderDao>();
                if (EnableProviderAssignmentConflictValidation && (req.ProgramId ?? 0) != 32)
                {
                    foreach (var grp in providerList.GroupBy(p => p.ProgramId ?? req.ProgramId ?? 0))
                    {
                        int progId = grp.Key;
                        if (progId <= 0 || progId == 32) continue;
                        var checkIds = grp.Select(p => p.ProviderId).Distinct().ToList();
                        var confs = repo.GetProviderAssignmentConflicts(
                            checkIds,
                            progId,
                            req.UserId,
                            masterId > 0 ? masterId : (int?)null);
                        if (confs != null && confs.Count > 0)
                        {
                            assigned.AddRange(confs);
                        }
                    }
                }

                if (assigned.Count > 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Selected provider(s) already assigned to another user for this program.",
                        errors = assigned.Select(x =>
                                "ProviderId: " + x.ProviderId +
                                " (User: " + (string.IsNullOrWhiteSpace(x.UserName) ? x.UserId.ToString() : x.UserName) + ")")
                            .Distinct()
                            .ToList()
                    });
                }

                return Json(new { success = true });
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to validate providers.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult CheckProviderConflict(int providerId, int programId, int userId, int masterId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            bool isEdit = masterId > 0;
            if (isEdit && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });
            if (!isEdit && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            if (providerId <= 0 || programId <= 0)
                return Json(new { success = false, message = "Program and provider are required." });

            if (!EnableProviderAssignmentConflictValidation || programId == 32)
                return Json(new { success = true, conflict = false });

            try
            {
                var repo = new UserWiseProviderAssignRepository();
                var conflict = repo.GetProviderAssignmentConflict(
                    providerId,
                    programId,
                    userId > 0 ? userId : (int?)null,
                    masterId > 0 ? masterId : (int?)null);

                if (conflict != null && conflict.UserId > 0)
                {
                    return Json(new
                    {
                        success = true,
                        conflict = true,
                        assignedUserId = conflict.UserId,
                        assignedUserName = conflict.UserName
                    });
                }

                return Json(new { success = true, conflict = false });
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to validate provider.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] UserWiseProviderAssignMasterDao model)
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
            bool isEdit = model != null && model.UserWiseProviderAssignMasterId > 0;
            if (isEdit && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });
            if (!isEdit && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            var errors = new List<string>();
            if (model.UserId <= 0) errors.Add("User is required.");

            var providers = (model.Providers ?? new List<UserWiseProviderAssignDetailDao>())
                .Where(d => d.ProviderId > 0)
                .ToList();

            if (providers.Count == 0)
                errors.Add("Please add at least one provider.");
            else if (providers.Any(d => (d.ProgramId ?? model.ProgramId) <= 0))
                errors.Add("Every selected provider must have a valid Program.");

            if (model.ProgramId <= 0 && providers.Count > 0)
            {
                model.ProgramId = providers.First().ProgramId ?? 0;
            }

            errors = errors.Distinct().ToList();
            if (errors.Count > 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Validation failed.",
                    errors
                });
            }

            try
            {
                var repo = new UserWiseProviderAssignRepository();
                if (model.UserWiseProviderAssignMasterId == 0 && model.UserId > 0)
                {
                    var existing = repo.GetByUserId(model.UserId);
                    if (existing != null && existing.UserWiseProviderAssignMasterId > 0)
                    {
                        model.UserWiseProviderAssignMasterId = existing.UserWiseProviderAssignMasterId;
                    }
                }

                bool isNew = model.UserWiseProviderAssignMasterId == 0;

                var assigned = new List<UserWiseProviderAssignedProviderDao>();
                if (EnableProviderAssignmentConflictValidation && model.ProgramId != 32)
                {
                    foreach (var grp in providers.GroupBy(p => p.ProgramId ?? model.ProgramId))
                    {
                        int progId = grp.Key;
                        if (progId <= 0 || progId == 32) continue;
                        var checkIds = grp.Select(p => p.ProviderId).Distinct().ToList();
                        var confs = repo.GetProviderAssignmentConflicts(
                            checkIds,
                            progId,
                            model.UserId,
                            model.UserWiseProviderAssignMasterId > 0 ? model.UserWiseProviderAssignMasterId : (int?)null);
                        if (confs != null && confs.Count > 0)
                        {
                            assigned.AddRange(confs);
                        }
                    }
                }

                if (assigned.Count > 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Selected provider(s) already assigned to another user for this program.",
                        errors = assigned.Select(x =>
                                "ProviderId: " + x.ProviderId +
                                " (User: " + (string.IsNullOrWhiteSpace(x.UserName) ? x.UserId.ToString() : x.UserName) + ")")
                            .Distinct()
                            .ToList()
                    });
                }

                model.Providers = providers;
                int id = repo.SaveWithDetails(model, userId.Value);

                return Json(new
                {
                    success = true,
                    message = isNew
                        ? "User provider assignment created successfully."
                        : "User provider assignment updated successfully.",
                    id
                });
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to save user provider assignment: " + ex.Message,
                    errors = new List<string> { ex.Message }
                });
            }
        }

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
                return Json(new { success = false, message = "You do not have edit permission." });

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
