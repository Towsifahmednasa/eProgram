using System;

namespace EPROGRAM.DAO.Entities.ApprovalManagement
{
    public class TrainingApprovalParticipantRowDao
    {
        public int TrainingParticipantRequestId { get; set; }
        public int ProviderId { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Program { get; set; } = string.Empty;
        public DateTime? BasicTrainingDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
