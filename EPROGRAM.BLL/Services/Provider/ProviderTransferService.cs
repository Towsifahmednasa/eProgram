using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Provider
{
    public class ProviderTransferService : IProviderTransferService
    {
        private readonly ProviderTransferRepository _repo;
        private readonly AuthUserRepository _userRepo;

        public ProviderTransferService(ProviderTransferRepository repo, AuthUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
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
                return Response.Fail("Failed to load users.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProvidersByUser(int userId)
        {
            try
            {
                if (userId <= 0)
                    return Response.Fail("User is required.");

                var list = _repo.GetProvidersByUser(userId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load assigned providers.", new List<string> { ex.Message });
            }
        }

        public BaseResponse TransferProviders(int fromUserId, int toUserId, IEnumerable<int> providerIds, int currentUserId)
        {
            try
            {
                if (fromUserId <= 0 || toUserId <= 0 || fromUserId == toUserId)
                    return Response.Fail("Invalid user selection.", new List<string> { "From/To user must be different." });

                var ids = (providerIds ?? new List<int>()).Where(x => x > 0).Distinct().ToList();
                if (ids.Count == 0)
                    return Response.Fail("Please select at least one provider.");

                bool ok = _repo.TransferProviders(fromUserId, toUserId, ids, currentUserId);
                if (!ok)
                    return Response.Fail("Transfer failed.");

                return Response.Ok(true, "Providers transferred successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to transfer providers.", new List<string> { ex.Message });
            }
        }
    }
}
