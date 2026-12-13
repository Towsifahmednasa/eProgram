namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardGmpMonthlySummaryDao
    {
        public string MonthLabel { get; set; } = string.Empty;
        public int? TotalGMPServices { get; set; }
        public int? TotalMalnourished { get; set; }
    }
}
