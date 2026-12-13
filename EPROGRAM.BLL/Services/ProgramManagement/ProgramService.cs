using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.ProgramManagement
{
    public class ProgramService : IProgramService
    {
        private readonly ProgramRepository _progRepo;

        // MAPPING repos (Program/Project ? others)

        private readonly ProgramProviderGroupRepository _pgRepo;                  // Project ? ProviderGroup
        private readonly ProgramProviderGroupDescriptionRepository _pgdRepo;      // Project ? ProviderGroupDescription
        private readonly ProgramProjectKeyIndicatorRepository _progKpiRepo;       // Project ? KPI
        private readonly ProgramDocumentTypeRepository _progDocRepo;             // Project ? DocumentType
        private readonly ProgramPeriodRepository _programPeriodRepo;             // Project ? ProgramPeriod

        private readonly ProgramValidator _validator;

        public ProgramService(
            ProgramRepository progRepo,
            ProgramProviderGroupRepository pgRepo,
            ProgramProviderGroupDescriptionRepository pgdRepo,
            ProgramProjectKeyIndicatorRepository progKpiRepo,
            ProgramDocumentTypeRepository progDocRepo,
            ProgramPeriodRepository programPeriodRepo)
        {
            _progRepo = progRepo;
            _pgRepo = pgRepo;
            _pgdRepo = pgdRepo;
            _progKpiRepo = progKpiRepo;
            _progDocRepo = progDocRepo;
            _programPeriodRepo = programPeriodRepo;

            _validator = new ProgramValidator(_progRepo);
        }

        // --------------------------------------------------
        // 1) List
        // --------------------------------------------------
        public BaseResponse GetAll(bool onlyActive)
        {
            try
            {
                var list = _progRepo.GetAll(onlyActive);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.",
                    new List<string> { ex.Message });
            }
        }

        // --------------------------------------------------
        // 2) Single program + mapping Ids
        // --------------------------------------------------
        public BaseResponse GetByIdWithMappings(int projectId)
        {
            try
            {
                var header = _progRepo.GetById(projectId);
                if (header == null)
                    return Response.Fail("Program not found.");

                // Load all mapping IDs from mapping repos
                header.ProviderGroupIds = _pgRepo.GetIdsByProject(projectId);
                header.ProviderGroupDescriptionIds = _pgdRepo.GetIdsByProject(projectId);
                header.ProjectKeyIndicatorIds = _progKpiRepo.GetIdsByProject(projectId);
                header.DocumentTypeIds = _progDocRepo.GetIdsByProject(projectId);
                header.ProgramPeriods = _programPeriodRepo.GetByProgramId(projectId);

                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program.",
                    new List<string> { ex.Message });
            }
        }

        // --------------------------------------------------
        // 3) Save header + mappings (Provider Group, PG Desc,
        //    KPI, Document Type)
        // --------------------------------------------------
        public BaseResponse SaveWithMappings(ProgramDao model, int currentUserId)
        {
            DataAccessManager? db = null;

            try
            {
                // ---------- VALIDATION ----------
                var validation = _validator.Validate(model);
                if (!validation.IsValid)
                {
                    var errors = validation.Errors
                                           .Select(e => e.ErrorMessage)
                                           .ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.ProjectId == 0;

                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                // ---------- HEADER SAVE ----------
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _progRepo.Insert(model, db);
                    model.ProjectId = newId;
                    if (newId <= 0)
                    {
                        throw new InvalidOperationException("Failed to Save.");
                    }
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _progRepo.Update(model, db);
                    if (!ok)
                    {
                        throw new InvalidOperationException("Failed to Save.");
                    }
                }

                int pid = model.ProjectId;
                if (pid <= 0)
                {
                    db.SqlConnectionClose(true);
                    return Response.Fail("Program is not saved.");
                }

                // ---------- NORMALISE LISTS ----------

                model.ProviderGroupIds ??= new List<int>();
                model.ProviderGroupDescriptionIds ??= new List<int>();
                model.ProjectKeyIndicatorIds ??= new List<int>();
                model.DocumentTypeIds ??= new List<int>();

                // ---------- DELETE OLD MAPPINGS ----------

                _pgRepo.DeleteByProject(pid, db);
                _pgdRepo.DeleteByProject(pid, db);
                _progKpiRepo.DeleteByProject(pid, db);
                _progDocRepo.DeleteByProject(pid, db);

                // ---------- INSERT NEW MAPPINGS ----------

                // Provider Group
                foreach (var id in model.ProviderGroupIds.Distinct())
                {
                    _pgRepo.Insert(pid, id, currentUserId, db);   // Insert(ProjectId, ProviderGroupId, EntryBy)
                }

                // Provider Group Description
                foreach (var id in model.ProviderGroupDescriptionIds.Distinct())
                {
                    _pgdRepo.Insert(pid, id, currentUserId, db);  // Insert(ProjectId, ProviderGroupDescriptionId, EntryBy)
                }

                // KPI
                foreach (var id in model.ProjectKeyIndicatorIds.Distinct())
                {
                    _progKpiRepo.Insert(pid, id, currentUserId, db); // Insert(ProjectId, ProjectKeyIndicatorId, EntryBy)
                }

                // Document Type
                foreach (var id in model.DocumentTypeIds.Distinct())
                {
                    _progDocRepo.Insert(pid, id, currentUserId, db); // Insert(ProjectId, DocumentTypeId, EntryBy)
                }

                if (model.StartingMonthId.HasValue && model.StartingMonthId.Value > 0 &&
                    model.ReportingCycleMonths.HasValue && model.ReportingCycleMonths.Value > 0)
                {
                    bool cycleSaved = _progRepo.SaveProgramWiseMonthCycle(pid, model.StartingMonthId, model.ReportingCycleMonths, currentUserId, db);
                    if (!cycleSaved)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Program month cycle save failed.");
                    }
                }

                // ---------- PROGRAM PERIOD SAVE ----------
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
                        bool ok = _programPeriodRepo.Update(period, db);
                        if (!ok)
                        {
                            db.SqlConnectionClose(true);
                            return Response.Fail("Program period update failed.");
                        }
                    }
                    else
                    {
                        int newPeriodId = _programPeriodRepo.Insert(period, db);
                        if (newPeriodId <= 0)
                        {
                            db.SqlConnectionClose(true);
                            return Response.Fail("Program period insert failed.");
                        }

                        period.ProgramPeriodId = newPeriodId;
                    }
                }

                string msg = isNew
                    ? "Program created successfully."
                    : "Program updated successfully.";

                db.SqlConnectionClose();
                return Response.Ok(model, msg);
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

                return Response.Fail("Failed to save program.",
                    new List<string> { ex.Message });
            }
        }

        private static bool HasPeriodData(ProgramPeriodDao period)
        {
            return period.ContactPeriodFrom.HasValue
                || period.ContactPeriodTo.HasValue
                || period.ProjectFundingAmount.HasValue
                || !string.IsNullOrWhiteSpace(period.PeriodStatus);
        }

        // --------------------------------------------------
        // 4) Soft delete program (header)
        // --------------------------------------------------
        public BaseResponse SoftDelete(int projectId, int currentUserId)
        {
            try
            {
                bool ok = _progRepo.SoftDelete(projectId, currentUserId);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "Program inactivated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete program.",
                    new List<string> { ex.Message });
            }
        }
    }
}



