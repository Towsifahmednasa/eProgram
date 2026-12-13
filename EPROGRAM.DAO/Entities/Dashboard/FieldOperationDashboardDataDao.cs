using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class FieldOperationDashboardDataDao
    {
        public string Title { get; set; } = "Field Operation Dashboard";
        public string Subtitle { get; set; } = "Operational overview by program and date range.";
        public List<FieldOperationProgramWiseActiveCountDao> ProgramWiseActiveCounts { get; set; } = new List<FieldOperationProgramWiseActiveCountDao>();
        public List<FieldOperationProgramWiseActiveCountDao> ProgramWiseDropoutProviderCounts { get; set; } = new List<FieldOperationProgramWiseActiveCountDao>();
        public List<FieldOperationProgramWiseActiveCountDao> ProgramWiseActiveProviderCounts { get; set; } = new List<FieldOperationProgramWiseActiveCountDao>();
    }

    public class FieldOperationProgramWiseActiveCountDao
    {
        public int ProgramId { get; set; }
        public string ProgramName { get; set; }
        public string ProgramShortName { get; set; } = string.Empty;
        public int ActiveCount { get; set; }
        public int? StartingMonthId { get; set; }
        public int? ReportingCycleMonths { get; set; }
    }

    public class FieldOperationPoFoDropdownDao
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int IsActive { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; } = string.Empty;
        public int ProgramId { get; set; }
    }

    public class FieldOperationProductTargetAchievementDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal AchievementAmount { get; set; }
    }

    public class FieldOperationRevenueTargetAchievementDao
    {
        public string Description { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal TargetQty { get; set; }
        public decimal AchievementQty { get; set; }
    }

    public class FieldOperationProductOutletCoverageDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int OutletCoverage { get; set; }
    }

    public class FieldOperationCoveredNonCoveredProviderDao
    {
        public int UserId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int TotalProviderCount { get; set; }
        public int AnyOfFiveOcCount { get; set; }
        public int SomaJectCount { get; set; }
        public int MoniMixCount { get; set; }
        public int MoniBiscuitCount { get; set; }
        public int VermicidCount { get; set; }
        public int FullCareCount { get; set; }
        public decimal VisitedOutletPercent { get; set; }
        public int NonVisitedOutletCount { get; set; }
        public int SingleVisitCount { get; set; }
        public int AllProvider { get; set; }
        public int NonvisitedCount { get; set; }
        public int MultipleVisitCount { get; set; }
    }

    public class FieldOperationCoverageProductColumnDao
    {
        public string ProductKey { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
    }

    public class FieldOperationCoveredNonCoveredProviderTableRowDao
    {
        public int UserId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int TotalProviderCount { get; set; }
        public int VisitedProviderCount { get; set; }
        public int AnyOcCount { get; set; }
        public decimal VisitedOutletPercent { get; set; }
        public int NonVisitedOutletCount { get; set; }
        public Dictionary<string, int> ProductCounts { get; set; } = new Dictionary<string, int>();
    }

    public class FieldOperationCoveredNonCoveredProviderTableDao
    {
        public List<FieldOperationCoverageProductColumnDao> ProductColumns { get; set; } = new List<FieldOperationCoverageProductColumnDao>();
        public List<FieldOperationCoveredNonCoveredProviderTableRowDao> Rows { get; set; } = new List<FieldOperationCoveredNonCoveredProviderTableRowDao>();
    }

    public class FieldOperationBasicRefresherTrainingCountDao
    {
        public int BasicTrainingCount { get; set; }
        public int RefresherTrainingCount { get; set; }
    }

    public class FieldOperationMaaSamabeshSummaryDao
    {
        public decimal TotalTarget { get; set; }
        public int TotalAchievement { get; set; }
        public int NumberOfParticipant { get; set; }
    }
}
