using EPROGRAM.Shared.Responses;
using System;

namespace EPROGRAM.BLL.Interfaces.ProviderTracking
{
    public interface IProviderTrackingService
    {
        BaseResponse GetTracking(string programIds);
        BaseResponse GetProgramDDL();
    }
}
