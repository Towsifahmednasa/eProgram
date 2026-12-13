using System;

namespace EPROGRAM.DAO.Entities.ChecklistResponse
{
    public class POWiseQASummaryDao
    {
        public int SubmissionId { get; set; }
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string ProgramCode { get; set; } = string.Empty;
        public string QuestionTitle { get; set; } = string.Empty;
        public string AnswerText { get; set; } = string.Empty;
        public int? QuestionSortOrder { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? AnswerCreatedAt { get; set; }
    }
}
