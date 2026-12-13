using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Checklist
{
    public interface IChecklistResponseReportService
    {
        BaseResponse GetReportList(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? setId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? userId,
            string? visitType = null);

        BaseResponse GetPermittedDropdowns(int? loginUserId);
        BaseResponse GetProgramProviderReportDDL();
        BaseResponse GetUserProviderReportDDL();
    }
}
