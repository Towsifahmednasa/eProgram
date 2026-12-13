using EPROGRAM.DAO.Entities.Provider;
using System.Collections.Generic;

namespace EPROGRAM.DAL.Interfaces.ApprovalManagement
{
    public interface IProviderUserAssignApprovalRepository
    {
        List<ProviderUserAssignApprovalQueueRowDao> GetQueue(int? programId, int? loginUserId);
        bool ApproveAssignments(int approvedByUserId, List<ProviderUserAssignApprovalItemRequest> items);
        bool RejectAssignment(int approvedByUserId, int providerUserAssignId, string? remarks);
    }
}
