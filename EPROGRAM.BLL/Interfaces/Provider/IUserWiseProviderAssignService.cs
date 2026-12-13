using System;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IUserWiseProviderAssignService
    {
        BaseResponse GetAll(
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
            int? loginUserId);
        BaseResponse GetByIdWithProviders(int id, int? districtId = null, int? thanaId = null, int? programId = null);
        BaseResponse GetByUserIdWithProviders(int userId);
        BaseResponse SaveWithProviders(UserWiseProviderAssignMasterDao model, int currentUserId);
        BaseResponse GetUserLookup();
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);
        BaseResponse GetProgramsByUserId(int userId);
        BaseResponse GetAreaOfficesByUserId(int userId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
