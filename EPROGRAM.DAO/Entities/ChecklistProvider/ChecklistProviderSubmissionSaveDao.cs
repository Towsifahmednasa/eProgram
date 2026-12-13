using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ChecklistProvider
{
    public class ChecklistProviderSubmissionSaveDao
    {
        public int ProviderId { get; set; }
        public int AssignmentId { get; set; }
        public int SetId { get; set; }
        public bool IsDraft { get; set; }
        public List<ChecklistProviderAnswerSaveDao> Answers { get; set; } = new List<ChecklistProviderAnswerSaveDao>();
    }

    public class ChecklistProviderAnswerSaveDao
    {
        public int QuestionId { get; set; }
        public int SetQuestionId { get; set; }
        public string AnswerType { get; set; } = string.Empty;
        public string? AnswerText { get; set; }
        public List<int>? SelectedOptionIds { get; set; }
        public string? ImageBase64 { get; set; }
    }
}
