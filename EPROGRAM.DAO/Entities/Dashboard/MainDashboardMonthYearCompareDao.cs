namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardMonthYearCompareDao
    {
        public string MonthLabel { get; set; } = string.Empty;
        public decimal LastYearValue { get; set; }
        public decimal CurrentYearValue { get; set; }
    }
}
