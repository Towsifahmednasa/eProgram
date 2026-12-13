using System.Collections.Generic;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IPinkStarProviderReactivationService
    {
        BaseResponse GetInactiveList(int? areaOfficeId, int? districtId, int? thanaId, string? searchTerm);
        BaseResponse Reactivate(PinkStarProviderReactivationRequestDao request, int reactivatedBy);
        BaseResponse GetReactivationHistory(int? providerId);
        BaseResponse GetFilterDropdowns(int? loginUserId);
    }
}
