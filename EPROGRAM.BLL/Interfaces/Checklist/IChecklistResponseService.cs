using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Checklist
{
    public interface IChecklistResponseService
    {
        BaseResponse GetProviderList(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId, int? sessionUserId);
        BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);
        BaseResponse GetSubmissionWithAnswers(int? submissionId);
    }
}
