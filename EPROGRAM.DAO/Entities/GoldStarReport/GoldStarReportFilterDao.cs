using System;

namespace EPROGRAM.DAO.Entities.GoldStarReport
{
    /// <summary>
    /// Filter parameters for the Gold Star Report (Thana x Product matrix).
    /// </summary>
    public class GoldStarReportFilterDao
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
        public string Office { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public string ProgramOfficerId { get; set; } = string.Empty;
        public string ProductList { get; set; } = string.Empty;
        public string SalesType { get; set; } = "All";
        public string ReportType { get; set; } = "Summary";
        public string SearchText { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool IsExport { get; set; } = false;
    }
}
