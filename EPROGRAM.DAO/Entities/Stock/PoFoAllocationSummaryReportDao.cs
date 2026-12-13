using System;

namespace EPROGRAM.DAO.Entities.Stock
{
    public class PoFoAllocationSummaryReportDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int FieldForceUserId { get; set; }
        public string FieldForceUserName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal TotalAllocatedQty { get; set; }
    }

    public class PoFoAllocationSummaryReportFilterDao
    {
        public int? AreaOfficeId { get; set; }
        public int? FieldForceUserId { get; set; }
        public int? ProductCategoryId { get; set; }
        public int? ProductId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
