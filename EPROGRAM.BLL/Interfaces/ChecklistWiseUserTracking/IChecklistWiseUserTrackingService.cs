using EPROGRAM.Shared.Responses;
using System;

namespace EPROGRAM.BLL.Interfaces.ChecklistWiseUserTracking
{
    public interface IChecklistWiseUserTrackingService
    {
        BaseResponse GetTracking(int userId, DateTime fromDate, DateTime toDate);
    }
}
