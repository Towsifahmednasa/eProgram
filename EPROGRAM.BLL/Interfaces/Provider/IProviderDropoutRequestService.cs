using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IProviderDropoutRequestService
    {
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetDropoutReasonDDL();
        BaseResponse GetList(
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            string? approvalStatus,
            DateTime? fromDate,
            DateTime? toDate,
            int? loginUserId,
            int? dropoutReasonId = null);
        BaseResponse GetProgramWiseUsers(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);

        //BaseResponse GetApproverDetails(int dropoutRequestId);
    }
}
