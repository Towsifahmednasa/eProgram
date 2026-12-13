using EPROGRAM.BLL.Interfaces.ApprovalManagement;
using EPROGRAM.DAL.Interfaces.ApprovalManagement;
using EPROGRAM.DAO.Entities.ApprovalManagement;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.ApprovalManagement
{
    public class TrainingApprovalService : ITrainingApprovalService
    {
        private readonly ITrainingApprovalRepository _repository;

        public TrainingApprovalService(ITrainingApprovalRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetApprovalQueue(int userId)
        {
            try
            {
                TrainingApprovalQueuePageDao data = _repository.GetApprovalQueue(userId);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load training approval queue.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetApprovalParticipants(int trainingParticipantRequestId)
        {
            try
            {
                if (trainingParticipantRequestId <= 0)
                {
                    return Response.Fail("Invalid request id.");
                }

                List<TrainingApprovalParticipantRowDao> data = _repository.GetApprovalParticipants(trainingParticipantRequestId);
                return Response.Ok(data, "Participants fetched successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load training participants.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse ProcessApprovalAction(int trainingParticipantRequestId, int userId, string action, string? remarks)
        {
            try
            {
                bool ok = _repository.ProcessApprovalAction(trainingParticipantRequestId, userId, action, remarks);
                if (!ok)
                {
                    return Response.Fail("Training approval action failed.");
                }

                string actionLabel = string.Equals(action, "return", StringComparison.OrdinalIgnoreCase)
                    ? "returned"
                    : "approved";

                return Response.Ok(trainingParticipantRequestId, $"Training request {actionLabel} successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to process training approval action.",
                    new List<string> { ex.Message });
            }
        }
    }
}
