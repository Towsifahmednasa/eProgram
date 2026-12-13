using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Checklist
{
    public interface IPOWiseQASummaryService
    {
        BaseResponse GetSetDDL(int? programId);
        BaseResponse GetProgramWiseUsers(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);

        BaseResponse GetPivotReport(
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? programId,
            int? setId,
            int? userId,
            int? sessionUserId,
            int pageNo,
            int pageSize,
            bool isExport,
            string? searchText);
    }
}
