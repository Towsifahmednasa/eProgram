using System;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Interfaces.Dashboard
{
    public interface ICommunityMobilizationDashboardRepository
    {
        CommunityMobilizationDashboardDataDao GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate);
    }
}
