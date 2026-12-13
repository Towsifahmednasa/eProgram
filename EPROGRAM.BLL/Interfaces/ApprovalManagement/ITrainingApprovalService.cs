using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ApprovalManagement
{
    public interface ITrainingApprovalService
    {
        BaseResponse GetApprovalQueue(int userId);
        BaseResponse GetApprovalParticipants(int trainingParticipantRequestId);
        BaseResponse ProcessApprovalAction(int trainingParticipantRequestId, int userId, string action, string? remarks);
    }
}
