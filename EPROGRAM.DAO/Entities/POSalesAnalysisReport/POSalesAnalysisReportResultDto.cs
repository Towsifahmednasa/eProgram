using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.POSalesAnalysisReport
{
    public class POSalesAnalysisReportProductColumnDao
    {
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public decimal ColumnTotalQty { get; set; }
        public decimal ColumnTotalValue { get; set; }
        public int ColumnTotalOC { get; set; }
        public int ColumnTotalEC { get; set; }
    }

    public class POSalesAnalysisReportRowDao
    {
        public long SL { get; set; }
        public string RowDim { get; set; } = string.Empty;
        public string ProgramOfficerId { get; set; } = string.Empty;
        public string POName { get; set; } = string.Empty;
        public decimal RowTotalQty { get; set; }
        public decimal RowTotalValue { get; set; }
        public int RowTotalOC { get; set; }
        public int RowTotalEC { get; set; }
        public Dictionary<string, decimal> Quantities { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> Values { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, int> OCs { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> ECs { get; set; } = new Dictionary<string, int>();
    }

    public class POSalesAnalysisReportResultDto
    {
        public List<POSalesAnalysisReportProductColumnDao> ProductColumns { get; set; } = new List<POSalesAnalysisReportProductColumnDao>();
        public List<POSalesAnalysisReportRowDao> Rows { get; set; } = new List<POSalesAnalysisReportRowDao>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public decimal GrandTotalQty { get; set; }
        public decimal GrandTotalValue { get; set; }
        public int GrandTotalOC { get; set; }
        public int GrandTotalEC { get; set; }
    }

    public class POSalesProductItemDao
    {
        public string Product { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }

    public class POSalesAnalysisReportFilterDropdownsDto
    {
        public List<string> Offices { get; set; } = new List<string>();
        public List<string> Categories { get; set; } = new List<string>();
        public List<POSalesProductItemDao> ProductItems { get; set; } = new List<POSalesProductItemDao>();
    }
}
