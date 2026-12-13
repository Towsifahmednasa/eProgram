using System;

namespace EPROGRAM.DAO.Entities.BlueStarMonthlyServicePerformance
{
    public class BlueStarMonthlyServicePerformanceUploadRowDao
    {
        public string ProgramCode { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public string Quantity { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
    }
}
