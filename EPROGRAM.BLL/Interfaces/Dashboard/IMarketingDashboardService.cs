using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Dashboard
{
    public interface IMarketingDashboardService
    {
        BaseResponse GetDashboardData(string? productCode, DateTime? dateFrom, DateTime? dateTo, string? salesTargetUnitMode);
    }
}
