using System;

namespace EPROGRAM.DAO.Entities.EdmsReport
{
    public class EdmsReportFilterDao
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
        public int? ProgramId { get; set; }
        public string ProgramOfficerId { get; set; } = string.Empty;
        public string ReportType { get; set; } = "ProviderList"; // "ProviderList", "Summary", or "Details"
        public string SearchText { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool IsExport { get; set; } = false;
    }
}
