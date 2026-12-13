using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ChecklistResponse
{
    public class ChecklistSubmissionAnswerDao
    {
        public int SubmissionId { get; set; }
        public int UserId { get; set; }
        public int ProgramId { get; set; }
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public int AssignmentId { get; set; }
        public int SetId { get; set; }
        public bool IsDraft { get; set; }
        public string SetCode { get; set; } = string.Empty;
        public string SetName { get; set; } = string.Empty;

        public int? AnswerId { get; set; }
        public int? QuestionId { get; set; }
        public int? SetQuestionId { get; set; }
        public string AnswerType { get; set; } = string.Empty;
        public string AnswerText { get; set; } = string.Empty;
        public string SelectedOptionIdsJson { get; set; } = string.Empty;
        public string OptionTextsJson { get; set; } = string.Empty;
        public string ImageBase64 { get; set; } = string.Empty;
        public DateTime? AnswerCreatedAt { get; set; }
        public int? SortOrder { get; set; }
        public string QuestionTitle { get; set; } = string.Empty;
        public string QuestionDescription { get; set; } = string.Empty;
        public List<ChecklistSubmissionOptionDao> QuestionOptions { get; set; } = new List<ChecklistSubmissionOptionDao>();
    }

    public class ChecklistSubmissionOptionDao
    {
        public int QuestionOptionId { get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }
}
