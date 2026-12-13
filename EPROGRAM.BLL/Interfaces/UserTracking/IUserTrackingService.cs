using EPROGRAM.Shared.Responses;
using System;

namespace EPROGRAM.BLL.Interfaces.UserTracking
{
    public interface IUserTrackingService
    {
        BaseResponse GetTracking(int userId, DateTime trackDate);
    }
}
