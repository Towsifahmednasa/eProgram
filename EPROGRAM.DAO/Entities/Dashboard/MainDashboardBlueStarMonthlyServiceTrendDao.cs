using System;

namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardBlueStarMonthlyServiceTrendDao
    {
        public string ServiceName { get; set; } = string.Empty;
        public DateTime? MonthStart { get; set; }
        public string MonthLabel { get; set; } = string.Empty;
        public decimal ServiceCount { get; set; }
    }
}
