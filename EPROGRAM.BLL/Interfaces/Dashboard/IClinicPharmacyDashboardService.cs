using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Dashboard
{
    public interface IClinicPharmacyDashboardService
    {
        BaseResponse GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate);
    }
}
