using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProviderLocationTracking
{
    public interface IProviderLocationTrackingService
    {
        BaseResponse GetTracking(string programIds);
        BaseResponse GetProgramDDL();
    }
}
