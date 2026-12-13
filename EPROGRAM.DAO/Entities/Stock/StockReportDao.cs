using System;

namespace EPROGRAM.DAO.Entities.Stock
{
    public class CurrentStockReportDao
    {
        public int StockId { get; set; }
        public int? AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public string ChallanNo { get; set; } = string.Empty;
        public string ChallanDate { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal AllocatedQty { get; set; }
        public decimal CurrentBalance { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string EntryDate { get; set; } = string.Empty;
    }

    public class CurrentStockReportFilterDao
    {
        public int? AreaOfficeId { get; set; }
        public int? ProductCategoryId { get; set; }
        public int? ProductId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int StockStatus { get; set; } = 0; // 0=All, 1=Available>0, 2=Zero
    }

    public class PoFoAllocationReportDao
    {
        public int PoFoAssignMasterId { get; set; }
        public int PoFoAssignDetailId { get; set; }
        public string AllocationDate { get; set; } = string.Empty;
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int FieldForceUserId { get; set; }
        public string FieldForceUserName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal AllocatedQty { get; set; }
        public string AllocatedByName { get; set; } = string.Empty;
        public string EntryDateTime { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }

    public class PoFoAllocationReportFilterDao
    {
        public int? AreaOfficeId { get; set; }
        public int? FieldForceUserId { get; set; }
        public int? ProductCategoryId { get; set; }
        public int? ProductId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class ProductCategoryDDLDao
    {
        public int ProductCategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
