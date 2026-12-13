using System;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Interfaces.Dashboard
{
    public interface IClinicPharmacyDashboardRepository
    {
        ClinicPharmacyDashboardDataDao GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate);
    }
}
