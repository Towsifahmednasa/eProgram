using System;

namespace EPROGRAM.DAO.Entities.GMPMonthlySummaryUpload
{
    public class GMPMonthlySummaryListRowDao
    {
        public int GMPMonthlySummaryId { get; set; }
        public int ReportYear { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int? TotalGMPServices { get; set; }
        public int? TotalMalnourished { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
