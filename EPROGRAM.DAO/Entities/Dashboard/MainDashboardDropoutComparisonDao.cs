namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardDropoutComparisonDao
    {
        public string Label { get; set; } = string.Empty;
        public int DropoutCount { get; set; }
        public decimal DropoutRate { get; set; }
    }
}
