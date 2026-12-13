using System;

namespace EPROGRAM.DAO.Entities.Stock
{
    public class CurrentStockSummaryReportDao
    {
        public int? AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ChallanNo { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal AllocatedQty { get; set; }
        public decimal CurrentBalance { get; set; }
    }

    public class CurrentStockSummaryReportFilterDao
    {
        public int? AreaOfficeId { get; set; }
        public int? ProductCategoryId { get; set; }
        public int? ProductId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int StockStatus { get; set; } = 0; // 0=All, 1=Available>0, 2=Zero
    }
}
