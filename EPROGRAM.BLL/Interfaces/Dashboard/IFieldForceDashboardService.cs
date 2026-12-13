using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Dashboard
{
    public interface IFieldForceDashboardService
    {
        BaseResponse GetProviderVisitCounts();
        BaseResponse GetTeleJiggashaDashboardData();
    }
}
