using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ProgramProductsSalesReport
{
    public class ProgramProductsSalesReportResultDto
    {
        public List<ProgramProductsSalesReportRowDao> Items { get; set; } = new List<ProgramProductsSalesReportRowDao>();
        public ProgramProductsSalesReportSummaryDao Summary { get; set; } = new ProgramProductsSalesReportSummaryDao();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
