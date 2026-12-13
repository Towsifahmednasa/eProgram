using System;
using EPROGRAM.DAL.Interfaces.Dashboard;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Repositories.Dashboard
{
    public class ClinicPharmacyDashboardRepository : IClinicPharmacyDashboardRepository
    {
        public ClinicPharmacyDashboardDataDao GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            return new ClinicPharmacyDashboardDataDao();
        }
    }
}
