using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ApprovalManagement
{
    public class TrainingApprovalQueueRowDao
    {
        public int TrainingParticipantRequestId { get; set; }
        public int TrainingInfoMasterId { get; set; }
        public int RequestedByUserId { get; set; }
        public string RequestedByUserName { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int CurrentStep { get; set; }
        public string TrainingName { get; set; } = string.Empty;
        public string VenuAndAddress { get; set; } = string.Empty;
        public int ProgramId { get; set; }
        public string ProgramShortName { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int TrainingTeamMasterId { get; set; }
        public string TrainingTeamName { get; set; } = string.Empty;
        public List<TrainingApprovalParticipantRowDao> Participants { get; set; } = new List<TrainingApprovalParticipantRowDao>();
        private int _participantCount;
        public int ParticipantCount
        {
            get => _participantCount > 0 ? _participantCount : (Participants?.Count ?? 0);
            set => _participantCount = value;
        }
    }
}
