namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardTargetAchievementDao
    {
        public string Label { get; set; } = string.Empty;
        public int? TargetCount { get; set; }
        public int? AchievementCount { get; set; }
        public int? TotalProviderCount { get; set; }
        public int? SingleVisitCount { get; set; }
        public int? MultipleVisitCount { get; set; }
        public decimal? VisitPercentage { get; set; }
    }
}
