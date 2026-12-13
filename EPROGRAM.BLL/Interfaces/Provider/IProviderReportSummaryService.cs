using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    /// <summary>
    /// Service contract for Provider Report Summary queries and filter dropdowns.
    /// </summary>
    public interface IProviderReportSummaryService
    {
        BaseResponse GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null
        );

        BaseResponse GetProgramProviderReportDDL();
        BaseResponse GetUserProviderReportDDL();
        BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);
    }
}

