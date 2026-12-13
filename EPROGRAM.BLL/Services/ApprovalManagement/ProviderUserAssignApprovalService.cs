using EPROGRAM.BLL.Interfaces.ApprovalManagement;
using EPROGRAM.DAL.Interfaces.ApprovalManagement;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.ApprovalManagement
{
    public class ProviderUserAssignApprovalService : IProviderUserAssignApprovalService
    {
        private readonly IProviderUserAssignApprovalRepository _repo;

        public ProviderUserAssignApprovalService(IProviderUserAssignApprovalRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetQueue(int? programId, int? loginUserId)
        {
            try
            {
                var rows = _repo.GetQueue(programId, loginUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider assignment approval queue.", new List<string> { ex.Message });
            }
        }

        public BaseResponse ApproveAssignments(int approvedByUserId, List<ProviderUserAssignApprovalItemRequest> items)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return Response.Fail("No assignments selected for approval.");
                }

                bool ok = _repo.ApproveAssignments(approvedByUserId, items);
                if (!ok)
                {
                    return Response.Fail("Failed to approve provider assignments.");
                }

                return Response.Ok(true, "Provider assignments approved and finalized successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Error while approving provider assignments: " + ex.Message, new List<string> { ex.Message });
            }
        }

        public BaseResponse RejectAssignment(int approvedByUserId, int providerUserAssignId, string? remarks)
        {
            try
            {
                if (providerUserAssignId <= 0)
                {
                    return Response.Fail("Invalid assignment id.");
                }

                bool ok = _repo.RejectAssignment(approvedByUserId, providerUserAssignId, remarks);
                if (!ok)
                {
                    return Response.Fail("Failed to reject provider assignment.");
                }

                return Response.Ok(true, "Provider assignment rejected successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Error while rejecting provider assignment: " + ex.Message, new List<string> { ex.Message });
            }
        }
    }
}
