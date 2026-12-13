using System;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Interfaces.Dashboard
{
    public interface IMarketingDashboardRepository
    {
        MarketingOperationDashboardDataDao GetDashboardData(string? productCode, DateTime? dateFrom, DateTime? dateTo, string? salesTargetUnitMode);
    }
}
