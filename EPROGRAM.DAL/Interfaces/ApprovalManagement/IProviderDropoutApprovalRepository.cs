using EPROGRAM.DAO.Entities.ApprovalManagement;

namespace EPROGRAM.DAL.Interfaces.ApprovalManagement
{
    public interface IProviderDropoutApprovalRepository
    {
        ProviderDropoutApprovalQueuePageDao GetApprovalQueue(int userId);
        bool ProcessApprovalAction(int dropoutRequestId, int userId, string action, string? remarks);
    }
}
