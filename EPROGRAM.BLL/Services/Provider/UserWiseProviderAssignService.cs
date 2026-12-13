using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Validators.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.Provider
{
    public class UserWiseProviderAssignService : IUserWiseProviderAssignService
    {
        private readonly UserWiseProviderAssignRepository _repo;
        private readonly AuthUserRepository _userRepo;
        private readonly ProviderMasterRepository _providerRepo;

        public UserWiseProviderAssignService(
            UserWiseProviderAssignRepository repo,
            AuthUserRepository userRepo,
            ProviderMasterRepository providerRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
            _providerRepo = providerRepo;
        }

        public BaseResponse GetByIdWithProviders(int id, int? districtId = null, int? thanaId = null, int? programId = null)
        {
            try
            {
                var master = _repo.GetById(id);
                if (master == null)
                    return Response.Fail("User provider assignment not found.");

                var providers = _repo.GetDetailsByMaster(id, thanaId, districtId, programId);
                if (RequiresProviderLookup(providers))
                    MapProviderInfo(providers);

                master.Providers = providers;
                return Response.Ok(master);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user provider assignment.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAll(
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            DateTime? fromDate,
            DateTime? toDate,
            int? loginUserId)
        {
            try
            {
                var list = _repo.GetAll(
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
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user provider assignments.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByUserIdWithProviders(int userId)
        {
            try
            {
                var master = _repo.GetByUserId(userId);
                if (master == null)
                    return Response.Ok<UserWiseProviderAssignMasterDao?>(null);

                if (master.UserWiseProviderAssignMasterId > 0)
                {
                    var providers = _repo.GetDetailsByMaster(master.UserWiseProviderAssignMasterId, null, null);
                    if (RequiresProviderLookup(providers))
                        MapProviderInfo(providers);
                    master.Providers = providers;
                }
                return Response.Ok(master);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user provider assignment.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithProviders(UserWiseProviderAssignMasterDao model, int currentUserId)
        {
            DataAccessManager? db = null;
            try
            {
                var validator = new UserWiseProviderAssignValidator();
                var validation = validator.Validate(model);

                if (!validation.IsValid)
                {
                    var errors = validation.Errors
                        .Select(e => e.ErrorMessage)
                        .Distinct()
                        .ToList();

                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.UserWiseProviderAssignMasterId == 0;

                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model, db);
                    model.UserWiseProviderAssignMasterId = newId;
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model, db);
                    if (!ok)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Update failed.");
                    }
                }

                if (model.UserWiseProviderAssignMasterId > 0)
                {
                    bool detailOk = _repo.SaveDetailsByMaster(
                        model.UserWiseProviderAssignMasterId,
                        model.ProgramId,
                        model.Providers,
                        db);

                    if (!detailOk)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Failed to save providers.");
                    }
                }

                string msg = isNew
                    ? "User provider assignment created successfully."
                    : "User provider assignment updated successfully.";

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

                return Response.Fail("Failed to save user provider assignment.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetUserLookup()
        {
            try
            {
                var users = _userRepo.GetEmployeeDropdown();
                return Response.Ok(users);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                var list = _repo.GetProgramDDL(loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                var list = _repo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPermittedDropdowns(int? loginUserId)
        {
            try
            {
                return Response.Ok(_providerRepo.GetPermittedDropdowns(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load permitted filters.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramsByUserId(int userId)
        {
            try
            {
                if (userId <= 0)
                    return Response.Fail("User is required.");

                var list = _repo.GetProgramsByUserId(userId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAreaOfficesByUserId(int userId)
        {
            try
            {
                if (userId <= 0)
                    return Response.Fail("User is required.");

                var list = _repo.GetAreaOfficesByUserId(userId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load area offices.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                bool ok = _repo.Delete(id);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "User provider assignment deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete user provider assignment.",
                    new List<string> { ex.Message });
            }
        }

        private void MapProviderInfo(List<UserWiseProviderAssignDetailDao> providers)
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

        private static bool RequiresProviderLookup(List<UserWiseProviderAssignDetailDao> providers)
        {
            if (providers == null || providers.Count == 0)
                return false;

            return providers.Any(p =>
                string.IsNullOrWhiteSpace(p.ProviderCode)
                || string.IsNullOrWhiteSpace(p.ProviderName)
                || string.IsNullOrWhiteSpace(p.MobileNo));
        }
    }
}
