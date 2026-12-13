using System;

namespace EPROGRAM.DAO.Entities.GMPMonthlySummaryUpload
{
    public class GMPMonthlySummaryUploadRowDao
    {
        public int? ReportYear { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int? TotalGMPServices { get; set; }
        public int? TotalMalnourished { get; set; }
    }
}
