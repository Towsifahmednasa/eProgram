using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Validators.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Provider
{
    public class ProgramWiseProviderService : IProgramWiseProviderService
    {
        private readonly ProgramWiseProviderMasterRepository _masterRepo;
        private readonly ProgramWiseProviderDetailRepository _detailRepo;
        private readonly ProviderMasterRepository _providerRepo;

        public ProgramWiseProviderService(
            ProgramWiseProviderMasterRepository masterRepo,
            ProgramWiseProviderDetailRepository detailRepo,
            ProviderMasterRepository providerRepo)
        {
            _masterRepo = masterRepo;
            _detailRepo = detailRepo;
            _providerRepo = providerRepo;
        }

        public BaseResponse GetAll()
        {
            try
            {
                var list = _masterRepo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program wise providers.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByIdWithProviders(int id)
        {
            try
            {
                var master = _masterRepo.GetById(id);
                if (master == null)
                    return Response.Fail("Program wise provider not found.");

                var providers = _detailRepo.GetByMaster(id);
                MapProviderInfo(providers);
                master.Providers = providers;
                return Response.Ok(master);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program wise provider.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByProgramIdWithProviders(int programId)
        {
            try
            {
                var master = _masterRepo.GetByProgramId(programId);
                if (master == null)
                    return Response.Ok<ProgramWiseProviderMasterDao?>(null);

                if (master.ProgramWiseProviderMasterId > 0)
                {
                    var providers = _detailRepo.GetByMaster(master.ProgramWiseProviderMasterId);
                    MapProviderInfo(providers);
                    master.Providers = providers;
                }

                return Response.Ok(master);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program wise provider.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithProviders(ProgramWiseProviderMasterDao model, int currentUserId)
        {
            DataAccessManager? db = null;
            try
            {
                var validator = new ProgramWiseProviderValidator();
                var validation = validator.Validate(model);

                if (!validation.IsValid)
                {
                    var errors = validation.Errors
                        .Select(e => e.ErrorMessage)
                        .Distinct()
                        .ToList();

                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.ProgramWiseProviderMasterId == 0;
                if (isNew && model.ProgramId > 0)
                {
                    var existing = _masterRepo.GetByProgramId(model.ProgramId);
                    if (existing != null && existing.ProgramWiseProviderMasterId > 0)
                    {
                        model.ProgramWiseProviderMasterId = existing.ProgramWiseProviderMasterId;
                        isNew = false;
                    }
                }

                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _masterRepo.Insert(model, db);
                    model.ProgramWiseProviderMasterId = newId;
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _masterRepo.Update(model, db);
                    if (!ok)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Update failed.");
                    }
                }

                if (model.ProgramWiseProviderMasterId > 0)
                {
                    _detailRepo.DeleteByMaster(model.ProgramWiseProviderMasterId, db);

                    foreach (var provider in model.Providers ?? new List<ProgramWiseProviderDetailDao>())
                    {
                        provider.ProgramWiseProviderMasterId = model.ProgramWiseProviderMasterId;
                        _detailRepo.Insert(provider, db);
                    }
                }

                string msg = isNew
                    ? "Program wise provider tagging created successfully."
                    : "Program wise provider tagging updated successfully.";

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

                return Response.Fail("Failed to save program wise provider tagging.",
                    new List<string> { ex.Message });
            }
        }

        private void MapProviderInfo(List<ProgramWiseProviderDetailDao> providers)
        {
            if (providers == null || providers.Count == 0) return;

            bool needsLookup = providers.Any(p =>
                string.IsNullOrWhiteSpace(p.ProviderCode)
                || string.IsNullOrWhiteSpace(p.ProviderName)
                || string.IsNullOrWhiteSpace(p.MobileNo));

            if (!needsLookup) return;

            var ids = new HashSet<int>(
                providers.Where(p => p.ProviderId > 0)
                    .Select(p => p.ProviderId));

            if (ids.Count == 0) return;

            var (rows, _) = _providerRepo.GetList(null, null, null, null, null, null, null, null, null, null, null, null);
            var lookup = rows
                .Where(p => ids.Contains(p.ProviderId))
                .GroupBy(p => p.ProviderId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var p in providers)
            {
                if (lookup.TryGetValue(p.ProviderId, out var info))
                {
                    if (string.IsNullOrWhiteSpace(p.ProviderCode))
                        p.ProviderCode = info.ProviderCode;
                    if (string.IsNullOrWhiteSpace(p.ProviderName))
                        p.ProviderName = info.ProviderName;
                    if (string.IsNullOrWhiteSpace(p.MobileNo))
                        p.MobileNo = info.MobileNo;
                }
            }
        }
    }
}
