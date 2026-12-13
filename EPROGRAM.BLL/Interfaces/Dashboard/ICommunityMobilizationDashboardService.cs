using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Dashboard
{
    public interface ICommunityMobilizationDashboardService
    {
        BaseResponse GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate);
    }
}
