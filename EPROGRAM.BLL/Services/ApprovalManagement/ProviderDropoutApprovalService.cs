using EPROGRAM.BLL.Interfaces.ApprovalManagement;
using EPROGRAM.DAL.Interfaces.ApprovalManagement;
using EPROGRAM.DAO.Entities.ApprovalManagement;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.ApprovalManagement
{
    public class ProviderDropoutApprovalService : IProviderDropoutApprovalService
    {
        private readonly IProviderDropoutApprovalRepository _repository;

        public ProviderDropoutApprovalService(IProviderDropoutApprovalRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetApprovalQueue(int userId)
        {
            try
            {
                ProviderDropoutApprovalQueuePageDao data = _repository.GetApprovalQueue(userId);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider dropout approval queue.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse ProcessApprovalAction(int dropoutRequestId, int userId, string action, string? remarks)
        {
            try
            {
                bool ok = _repository.ProcessApprovalAction(dropoutRequestId, userId, action, remarks);
                if (!ok)
                {
                    return Response.Fail("Provider dropout approval action failed.");
                }

                string actionLabel = (string.Equals(action, "reject", StringComparison.OrdinalIgnoreCase) || string.Equals(action, "return", StringComparison.OrdinalIgnoreCase))
                    ? "returned"
                    : "approved";

                return Response.Ok(dropoutRequestId, $"Provider dropout request {actionLabel} successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to process provider dropout approval action.",
                    new List<string> { ex.Message });
            }
        }
    }
}
