using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Provider
{
    public class PinkStarProviderReactivationService : IPinkStarProviderReactivationService
    {
        private readonly PinkStarProviderReactivationRepository _repo;
        private readonly ProviderMasterRepository _providerRepo;
        private readonly AreaOfficeRepository _areaOfficeRepo;

        public PinkStarProviderReactivationService(
            PinkStarProviderReactivationRepository repo,
            ProviderMasterRepository providerRepo,
            AreaOfficeRepository areaOfficeRepo)
        {
            _repo = repo;
            _providerRepo = providerRepo;
            _areaOfficeRepo = areaOfficeRepo;
        }

        public BaseResponse GetInactiveList(int? areaOfficeId, int? districtId, int? thanaId, string? searchTerm)
        {
            try
            {
                var list = _repo.GetInactiveList(areaOfficeId, districtId, thanaId, searchTerm);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load inactive providers.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Reactivate(PinkStarProviderReactivationRequestDao request, int reactivatedBy)
        {
            try
            {
                if (request == null || request.ProviderId <= 0)
                {
                    return Response.Fail("Invalid provider selected for reactivation.");
                }

                if (string.IsNullOrWhiteSpace(request.ReactivationReason))
                {
                    return Response.Fail("Reactivation reason is required.");
                }

                bool result = _repo.Reactivate(request, reactivatedBy);
                if (result)
                {
                    return Response.Ok(true, "Pink Star provider reactivated successfully.");
                }

                return Response.Fail("Could not reactivate provider.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Error while reactivating provider.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetReactivationHistory(int? providerId)
        {
            try
            {
                var list = _repo.GetReactivationHistory(providerId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load reactivation history.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetFilterDropdowns(int? loginUserId)
        {
            try
            {
                var permitted = _providerRepo.GetPermittedDropdowns(loginUserId);
                if (permitted.AreaOffices == null || permitted.AreaOffices.Count == 0)
                {
                    var areaOffices = _areaOfficeRepo.GetDropdown();
                    if (areaOffices != null)
                    {
                        permitted.AreaOffices = areaOffices.Select(x => new ProviderEnrollmentAreaOfficeDropdownDao
                        {
                            AreaOfficeId = x.AreaOfficeId,
                            AreaOfficeName = x.AreaOfficeName
                        }).ToList();
                    }
                }

                return Response.Ok(permitted);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load filter dropdowns.", new List<string> { ex.Message });
            }
        }
    }
}
