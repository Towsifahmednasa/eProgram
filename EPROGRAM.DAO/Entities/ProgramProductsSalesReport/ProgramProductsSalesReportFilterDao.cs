using System;

namespace EPROGRAM.DAO.Entities.ProgramProductsSalesReport
{
    public class ProgramProductsSalesReportFilterDao
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Office { get; set; } = string.Empty;
        public string ProductList { get; set; } = string.Empty;
        public string SearchText { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool IsExport { get; set; } = false;
    }
}
