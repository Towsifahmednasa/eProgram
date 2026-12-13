using System;

namespace EPROGRAM.DAO.Entities.GSPExcelDataUploadForDashboard
{
    public class GSPExcelDataUploadForDashboardUploadRowDao
    {
        public string ProjectName { get; set; } = string.Empty;
        public DateTime? ReportingMonth { get; set; }
        public decimal? TotalProvider { get; set; }
        public decimal? Tuberculosis { get; set; }
        public decimal? Pregnancy { get; set; }
        public decimal? GMP { get; set; }
        public decimal? LAPMReferred { get; set; }
    }
}
