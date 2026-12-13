using System.Collections.Generic;
using EPROGRAM.DAO.Entities.ApprovalManagement;

namespace EPROGRAM.DAL.Interfaces.ApprovalManagement
{
    public interface ITrainingApprovalRepository
    {
        TrainingApprovalQueuePageDao GetApprovalQueue(int userId);
        List<TrainingApprovalParticipantRowDao> GetApprovalParticipants(int trainingParticipantRequestId);
        bool ProcessApprovalAction(int trainingParticipantRequestId, int userId, string action, string? remarks);
    }
}
