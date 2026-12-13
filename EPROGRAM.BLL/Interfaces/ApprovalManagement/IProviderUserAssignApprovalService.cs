using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Interfaces.ApprovalManagement
{
    public interface IProviderUserAssignApprovalService
    {
        BaseResponse GetQueue(int? programId, int? loginUserId);
        BaseResponse ApproveAssignments(int approvedByUserId, List<ProviderUserAssignApprovalItemRequest> items);
        BaseResponse RejectAssignment(int approvedByUserId, int providerUserAssignId, string? remarks);
    }
}
