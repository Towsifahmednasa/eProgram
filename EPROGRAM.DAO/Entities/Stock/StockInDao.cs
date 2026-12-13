using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.StockIn
{
    public class StockInDao
    {
        public int StockMasterId { get; set; }
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;

        public string? ChallanNo { get; set; }
        public DateTime? ChallanDate { get; set; }
        public DateTime? StockInDate { get; set; }
        public string? Remarks { get; set; }

        public int? ApprovalStatus { get; set; } = 1;
        public string ApprovalStatusText { get; set; } = "Pending";

        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        public int TotalItem { get; set; }
        public decimal TotalQty { get; set; }

        public List<StockInDetailDao> Details { get; set; } = new();
    }

    public class StockInDetailDao
    {
        public int StockDetailId { get; set; }
        public int StockMasterId { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;

        public int? UOMId { get; set; }
        public string UOM { get; set; } = string.Empty;

        public decimal Qty { get; set; }
    }

    public class AreaOfficeDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
    }

    public class ProductDDLDao
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;
        public int? UOMId { get; set; }
        public string UOM { get; set; } = string.Empty;
    }

    public class ProductWiseStockInDao
    {
        public int ProductId { get; set; }
        public string? ChallanNo { get; set; }
        public DateTime? ChallanDate { get; set; }
        public DateTime? StockInDate { get; set; }
        public string? Remarks { get; set; }
        public List<AreaOfficeStockAllocationDao> Allocations { get; set; } = new();
    }

    public class AreaOfficeStockAllocationDao
    {
        public int AreaOfficeId { get; set; }
        public string? AreaOfficeName { get; set; }
        public decimal Qty { get; set; }
    }
}
