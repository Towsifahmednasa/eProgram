using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.TrainingTarget
{
    public class TrainingTargetDao
    {
        public int TrainingTargetMasterId { get; set; }
        public int FinancialYearId { get; set; }
        public string FinancialYearName { get; set; } = string.Empty;
        public DateTime? FinancialYearStartDate { get; set; }
        public DateTime? FinancialYearEndDate { get; set; }
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string TrainingType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public List<TrainingTargetDetailDao> Details { get; set; } = new();
    }

    public class TrainingTargetListDao
    {
        public int TrainingTargetMasterId { get; set; }
        public int FinancialYearId { get; set; }
        public string FinancialYearName { get; set; } = string.Empty;
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string TrainingType { get; set; } = string.Empty;
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int TargetQty { get; set; }
    }

    public class TrainingTargetDetailDao
    {
        public int TrainingTargetDetailId { get; set; }
        public int TrainingTargetMasterId { get; set; }
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int TargetQty { get; set; }
    }
}
