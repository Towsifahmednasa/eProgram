using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Training
{
    public class TrainingTeamMasterDao
    {
        public int TrainingTeamMasterId { get; set; }
        public string TrainingName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool HasTraining { get; set; }
        public int? EntryBy { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public int MemberCount { get; set; }
        public List<TrainingTeamDetailDao> Members { get; set; } = new();
    }

    public class TrainingTeamDetailDao
    {
        public int TrainingTeamDetailId { get; set; }
        public int TrainingTeamMasterId { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserCode { get; set; }
        public string? DesignationName { get; set; }
    }
}
