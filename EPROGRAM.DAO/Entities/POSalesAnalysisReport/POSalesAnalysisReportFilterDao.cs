using System;

namespace EPROGRAM.DAO.Entities.POSalesAnalysisReport
{
    /// <summary>
    /// Filter parameters for the PO Sales Analysis Report.
    /// </summary>
    public class POSalesAnalysisReportFilterDao
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string RowBy { get; set; } = "Area";
        public string ColumnBy { get; set; } = "Product";
        public string UnitType { get; set; } = "SalesUnit";
        public string OfficeList { get; set; } = string.Empty;
        public string POGroups { get; set; } = string.Empty;
        public string ProductList { get; set; } = string.Empty;
        public string SearchText { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool IsExport { get; set; } = false;
    }
}
