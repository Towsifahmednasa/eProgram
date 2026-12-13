using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Services.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProgramManagementController : Controller
    {
        private readonly IProgramService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProgramManagement";
        private const string MenuActionName = "ProgramList";
        private readonly ProgramRepository _programRepo;
        private readonly ProgramProviderGroupRepository _pgRepo;
        private readonly ProgramProviderGroupDescriptionRepository _pgdRepo;
        private readonly ProgramProjectKeyIndicatorRepository _kpiMapRepo;
        private readonly ProgramDocumentTypeRepository _docMapRepo;
        private readonly ProgramPeriodRepository _periodRepo;
        private readonly ProgramValidator _validator;

        // Masters

        private readonly DonorRepository _donorRepo;
        private readonly ProviderGroupRepository _providerGroupRepo;
        private readonly ProviderGroupDescriptionRepository _providerGroupDescRepo;
        private readonly ProjectKeyIndicatorRepository _projectKeyIndicatorRepo;
        private readonly DocumentTypeRepository _documentTypeRepo;
        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ProgramManagementController()
        {
            // Program header + mapping repos
            _programRepo = new ProgramRepository();
            _pgRepo = new ProgramProviderGroupRepository();
            _pgdRepo = new ProgramProviderGroupDescriptionRepository();
            _kpiMapRepo = new ProgramProjectKeyIndicatorRepository();
            _docMapRepo = new ProgramDocumentTypeRepository();
            _periodRepo = new ProgramPeriodRepository();

            _service = new ProgramService(_programRepo, _pgRepo, _pgdRepo, _kpiMapRepo, _docMapRepo, _periodRepo);
            _validator = new ProgramValidator(_programRepo);

            // Master repos (for GetMasters)
            _donorRepo = new DonorRepository();
            _providerGroupRepo = new ProviderGroupRepository();
            _providerGroupDescRepo = new ProviderGroupDescriptionRepository();
            _projectKeyIndicatorRepo = new ProjectKeyIndicatorRepository();
            _documentTypeRepo = new DocumentTypeRepository();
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
        public IActionResult ProgramList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult ProgramEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(ProgramList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(ProgramList));
            }

            ViewBag.ProjectId = id;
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

            var s = resp as SuccessResponse<List<ProgramDao>>;
            return Json(new
            {
                success = true,
                data = s?.Data ?? new List<ProgramDao>()
            });
        }

        [HttpGet]
        public JsonResult GetByIdWithMappings(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetByIdWithMappings(id);

            if (!resp.Success)
            {
                return Json(new
                {
                    success = false,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }

            var s = resp as SuccessResponse<ProgramDao>;
            return Json(new
            {
                success = true,
                data = s?.Data
            });
        }

        /// <summary>
        /// Masters for dropdowns / multi-selects on Program Setup page.
        /// Uses individual repositories instead of raw SQL helper.
        /// </summary>
        [HttpGet]
        public JsonResult GetMasters(int? projectId = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            // OnlyActive = true for all
            var donors = _donorRepo.GetDropdown();
            var providerGroups = _providerGroupRepo.GetDropdown(true);
            var providerGroupDescs = _providerGroupDescRepo.GetDropdown();
            var keyIndicators = _projectKeyIndicatorRepo.GetDropdown();
            var docTypes = _documentTypeRepo.GetDropdown();

            if (projectId.HasValue && projectId.Value > 0)
            {
                BaseResponse resp = _service.GetByIdWithMappings(projectId.Value);
                if (resp.Success)
                {
                    var s = resp as SuccessResponse<ProgramDao>;
                    var p = s?.Data;
                    if (p != null)
                    {
                        if (p.DonorId.HasValue && p.DonorId.Value > 0)
                            EnsureDonor(donors, p.DonorId.Value);

                        EnsureProviderGroups(providerGroups, p.ProviderGroupIds);
                        EnsureProviderGroupDescriptions(providerGroupDescs, p.ProviderGroupDescriptionIds);
                        EnsureKeyIndicators(keyIndicators, p.ProjectKeyIndicatorIds);
                        EnsureDocumentTypes(docTypes, p.DocumentTypeIds);
                    }
                }
            }

            return Json(new
            {
                success = true,

                donors = donors.ConvertAll(d => new
                {
                    Id = d.DonorId,
                    Name = d.DonorName
                }),

                providerGroups = providerGroups.ConvertAll(pg => new
                {
                    Id = pg.ProviderGroupId,
                    Name = pg.ProviderGroupName
                }),

                providerGroupDescriptions = providerGroupDescs.ConvertAll(pgd => new
                {
                    Id = pgd.ProviderGroupDescriptionId,
                    Name = pgd.ProviderGroupDescriptionName
                }),

                keyIndicators = keyIndicators.ConvertAll(k => new
                {
                    Id = k.ProjectKeyIndicatorId,
                    Name = k.IndicatorName
                }),

                documentTypes = docTypes.ConvertAll(dt => new
                {
                    Id = dt.DocumentTypeId,
                    Name = dt.DocumentTypeName
                })
            });
        }

        private void EnsureDonor(List<DonorDao> donors, int donorId)
        {
            foreach (var d in donors)
            {
                if (d.DonorId == donorId)
                    return;
            }

            var donor = _donorRepo.GetById(donorId);
            if (donor != null)
                donors.Add(donor);
        }

        private void EnsureProviderGroups(List<ProviderGroupDao> list, List<int> ids)
        {
            if (ids == null || ids.Count == 0) return;

            var existing = new HashSet<int>();
            foreach (var x in list)
                existing.Add(x.ProviderGroupId);

            foreach (var id in ids)
            {
                if (id <= 0 || existing.Contains(id)) continue;

                var item = _providerGroupRepo.GetById(id);
                if (item != null)
                {
                    list.Add(item);
                    existing.Add(id);
                    continue;
                }

                var prog = _programRepo.GetById(id);
                if (prog != null)
                {
                    var name = string.IsNullOrWhiteSpace(prog.ShortName)
                        ? prog.ProjectName
                        : prog.ShortName;

                    if (string.IsNullOrWhiteSpace(name))
                        name = "Program " + id;

                    list.Add(new ProviderGroupDao
                    {
                        ProviderGroupId = id,
                        ProviderGroupName = name
                    });
                    existing.Add(id);
                }
            }
        }

        private void EnsureProviderGroupDescriptions(List<ProviderGroupDescriptionDao> list, List<int> ids)
        {
            if (ids == null || ids.Count == 0) return;

            var existing = new HashSet<int>();
            foreach (var x in list)
                existing.Add(x.ProviderGroupDescriptionId);

            foreach (var id in ids)
            {
                if (id <= 0 || existing.Contains(id)) continue;

                var item = _providerGroupDescRepo.GetById(id);
                if (item != null)
                {
                    list.Add(item);
                    existing.Add(id);
                }
            }
        }

        private void EnsureKeyIndicators(List<ProjectKeyIndicatorDao> list, List<int> ids)
        {
            if (ids == null || ids.Count == 0) return;

            var existing = new HashSet<int>();
            foreach (var x in list)
                existing.Add(x.ProjectKeyIndicatorId);

            foreach (var id in ids)
            {
                if (id <= 0 || existing.Contains(id)) continue;

                var item = _projectKeyIndicatorRepo.GetById(id);
                if (item != null)
                {
                    list.Add(item);
                    existing.Add(id);
                }
            }
        }

        private void EnsureDocumentTypes(List<DocumentTypeDao> list, List<int> ids)
        {
            if (ids == null || ids.Count == 0) return;

            var existing = new HashSet<int>();
            foreach (var x in list)
                existing.Add(x.DocumentTypeId);

            foreach (var id in ids)
            {
                if (id <= 0 || existing.Contains(id)) continue;

                var item = _documentTypeRepo.GetById(id);
                if (item != null)
                {
                    list.Add(item);
                    existing.Add(id);
                }
            }
        }

        [HttpPost]
        public JsonResult SaveWithMappings([FromBody] ProgramDao model)
        {
            if (model == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid request payload."
                });
            }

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
            bool isEdit = model.ProjectId > 0;
            if (isEdit && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            DataAccessManager? db = null;

            try
            {
                var validation = _validator.Validate(model);
                if (!validation.IsValid)
                {
                    var errors = validation.Errors
                        .Select(e => e.ErrorMessage)
                        .Distinct()
                        .ToList();

                    return Json(new
                    {
                        success = false,
                        message = "Validation failed.",
                        errors
                    });
                }

                bool isNew = model.ProjectId == 0;

                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                if (isNew)
                {
                    model.EntryBy = userId.Value;
                    int newId = _programRepo.Insert(model, db);
                    model.ProjectId = newId;
                    if (newId <= 0)
                    {
                        db.SqlConnectionClose(true);
                        return Json(new
                        {
                            success = false,
                            message = "Program is not saved."
                        });
                    }
                }
                else
                {
                    model.UpdateBy = userId.Value;
                    bool ok = _programRepo.Update(model, db);
                    if (!ok)
                    {
                        db.SqlConnectionClose(true);
                        return Json(new
                        {
                            success = false,
                            message = "Update failed."
                        });
                    }
                }

                int pid = model.ProjectId;
                if (pid <= 0)
                {
                    db.SqlConnectionClose(true);
                    return Json(new
                    {
                        success = false,
                        message = "Program is not saved."
                    });
                }

                model.ProviderGroupIds ??= new List<int>();
                model.ProviderGroupDescriptionIds ??= new List<int>();
                model.ProjectKeyIndicatorIds ??= new List<int>();
                model.DocumentTypeIds ??= new List<int>();

                _pgRepo.DeleteByProject(pid, db);
                _pgdRepo.DeleteByProject(pid, db);
                _kpiMapRepo.DeleteByProject(pid, db);
                _docMapRepo.DeleteByProject(pid, db);

                foreach (var id in model.ProviderGroupIds.Distinct())
                {
                    _pgRepo.Insert(pid, id, userId.Value, db);
                }

                foreach (var id in model.ProviderGroupDescriptionIds.Distinct())
                {
                    _pgdRepo.Insert(pid, id, userId.Value, db);
                }

                foreach (var id in model.ProjectKeyIndicatorIds.Distinct())
                {
                    _kpiMapRepo.Insert(pid, id, userId.Value, db);
                }

                foreach (var id in model.DocumentTypeIds.Distinct())
                {
                    _docMapRepo.Insert(pid, id, userId.Value, db);
                }


                if (model.StartingMonthId.HasValue && model.StartingMonthId.Value > 0 &&
                    model.ReportingCycleMonths.HasValue && model.ReportingCycleMonths.Value > 0)
                {
                    bool cycleSaved = isNew
                        ? _programRepo.SaveProgramWiseMonthCycle(pid, model.StartingMonthId, model.ReportingCycleMonths, userId.Value, db)
                        : _programRepo.UpdateProgramWiseMonthCycle(pid, model.StartingMonthId, model.ReportingCycleMonths, userId.Value, db);
                    if (!cycleSaved)
                    {
                        db.SqlConnectionClose(true);
                        return Json(new
                        {
                            success = false,
                            message = "Program month cycle save failed."
                        });
                    }
                }
                var period = model.ProgramPeriod;
                if (period != null && HasPeriodData(period))
                {
                    period.ProgramId = pid;

                    if (isNew)
                    {
                        period.ProgramPeriodId = 0;
                        period.PeriodStatus = "New";
                    }
                    else if (period.ProgramPeriodId <= 0 && string.IsNullOrWhiteSpace(period.PeriodStatus))
                    {
                        period.PeriodStatus = "Renew";
                    }

                    if (period.ProgramPeriodId > 0)
                    {
                        bool ok = _periodRepo.Update(period, db);
                        if (!ok)
                        {
                            db.SqlConnectionClose(true);
                            return Json(new
                            {
                                success = false,
                                message = "Program period update failed."
                            });
                        }
                    }
                    else
                    {
                        int newPeriodId = _periodRepo.Insert(period, db);
                        if (newPeriodId <= 0)
                        {
                            db.SqlConnectionClose(true);
                            return Json(new
                            {
                                success = false,
                                message = "Program period insert failed."
                            });
                        }

                        period.ProgramPeriodId = newPeriodId;
                    }
                }

                string msg = isNew
                    ? "Program created successfully."
                    : "Program updated successfully.";

                db.SqlConnectionClose();

                return Json(new
                {
                    success = true,
                    message = msg,
                    errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                try
                {
                    db?.SqlConnectionClose(true);
                }
                catch
                {
                    // ignore rollback/close errors; surface original exception
                }

                return Json(new
                {
                    success = false,
                    message = "Failed to save program.",
                    errors = new List<string> { ex.Message }
                });
            }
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

        private static bool HasPeriodData(ProgramPeriodDao period)
        {
            return period.ContactPeriodFrom.HasValue
                || period.ContactPeriodTo.HasValue
                || period.ProjectFundingAmount.HasValue
                || !string.IsNullOrWhiteSpace(period.PeriodStatus);
        }
    }
}







