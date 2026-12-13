using System;
using System.Collections.Generic;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IProviderReportService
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

        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);
        BaseResponse GetProgramProviderReportDDL();
        BaseResponse GetUserProviderReportDDL();
    }
}
