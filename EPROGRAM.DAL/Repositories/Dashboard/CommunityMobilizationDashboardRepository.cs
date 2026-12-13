using System;
using EPROGRAM.DAL.Interfaces.Dashboard;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Repositories.Dashboard
{
    public class CommunityMobilizationDashboardRepository : ICommunityMobilizationDashboardRepository
    {
        public CommunityMobilizationDashboardDataDao GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            return new CommunityMobilizationDashboardDataDao();
        }
    }
}
