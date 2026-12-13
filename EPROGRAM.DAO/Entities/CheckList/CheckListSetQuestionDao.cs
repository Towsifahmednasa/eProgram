using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.CheckList
{
    public class CheckListSetQuestionDao
    {
        public int SetQuestionId { get; set; }
        public int SetId { get; set; }
        public int QuestionId { get; set; }
        public string QuestionTitle { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsMandatory { get; set; }
    }

    public class CheckListSetDao
    {
        public int SetId { get; set; }
        public string SetCode { get; set; } = string.Empty;
        public string SetName { get; set; } = string.Empty;

        public int VersionNo { get; set; }
        public bool IsLatest { get; set; }
        public bool IsActive { get; set; }

        public string? ChangeSummary { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        // for UI
        public List<CheckListSetQuestionDao> Questions { get; set; } = new();
        public bool CreateNewVersion { get; set; }
    }
}
