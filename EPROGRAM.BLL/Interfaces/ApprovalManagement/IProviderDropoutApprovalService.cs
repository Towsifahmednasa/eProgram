using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ApprovalManagement
{
    public interface IProviderDropoutApprovalService
    {
        BaseResponse GetApprovalQueue(int userId);
        BaseResponse ProcessApprovalAction(int dropoutRequestId, int userId, string action, string? remarks);
    }
}
