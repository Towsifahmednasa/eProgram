using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ChecklistProvider
{
    public class ChecklistProviderSubmissionScreenDao
    {
        public ChecklistProviderDao Provider { get; set; } = new ChecklistProviderDao();
        public List<ChecklistProviderSetDao> ChecklistSets { get; set; } = new List<ChecklistProviderSetDao>();
    }

    public class ChecklistProviderSetDao
    {
        public int AssignmentId { get; set; }
        public int ProgramId { get; set; }
        public int SetId { get; set; }
        public string SetCode { get; set; } = string.Empty;
        public string SetName { get; set; } = string.Empty;
        public List<ChecklistProviderQuestionDao> Questions { get; set; } = new List<ChecklistProviderQuestionDao>();
    }

    public class ChecklistProviderQuestionDao
    {
        public int SetQuestionId { get; set; }
        public int SetId { get; set; }
        public int QuestionId { get; set; }
        public int SortOrder { get; set; }
        public string QuestionTitle { get; set; } = string.Empty;
        public string QuestionDescription { get; set; } = string.Empty;
        public string AnswerGroupType { get; set; } = string.Empty;
        public string QuestionTitleNorm { get; set; } = string.Empty;
        public bool IsMandatory { get; set; }
        public bool IsFileUpload { get; set; }
        public List<ChecklistProviderQuestionOptionDao> Options { get; set; } = new List<ChecklistProviderQuestionOptionDao>();
    }

    public class ChecklistProviderQuestionOptionDao
    {
        public int QuestionOptionId { get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsCorrectAnswer { get; set; }
    }
}
