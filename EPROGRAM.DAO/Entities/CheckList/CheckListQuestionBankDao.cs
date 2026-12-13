using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.CheckList
{
    public class CheckListQuestionBankDao
    {
        public int QuestionId { get; set; }
        public string QuestionTitle { get; set; } = string.Empty;
        public string? QuestionDescription { get; set; }
        public bool IsSignboard { get; set; }
        public string AnswerGroupType { get; set; } = string.Empty;
        public bool IsFileUpload { get; set; } 
        public bool IsActive { get; set; }
        public int UsedInSetCount { get; set; }
        public string UsedSetNames { get; set; } = string.Empty;

        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public List<CheckListQuestionBankOptionDao> Options { get; set; }
            = new List<CheckListQuestionBankOptionDao>();
    }

    public class CheckListQuestionBankOptionDao
    {
        public int QuestionOptionId { get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int? SortOrder { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
