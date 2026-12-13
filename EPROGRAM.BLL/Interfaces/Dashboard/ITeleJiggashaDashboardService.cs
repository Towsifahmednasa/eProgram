using EPROGRAM.Shared.Responses;
using System;

namespace EPROGRAM.BLL.Interfaces.Dashboard
{
    public interface ITeleJiggashaDashboardService
    {
        BaseResponse GetDashboardData(DateTime? fromDate, DateTime? toDate);
    }
}
