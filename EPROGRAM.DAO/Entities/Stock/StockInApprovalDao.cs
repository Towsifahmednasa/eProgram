using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.StockIn
{
    public class StockInApprovalQueueItemDao
    {
        public int StockMasterId { get; set; }
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public string? ChallanNo { get; set; }
        public DateTime? ChallanDate { get; set; }
        public DateTime? StockInDate { get; set; }
        public string? Remarks { get; set; }
        public int ApprovalStatus { get; set; } = 1;
        public string ApprovalStatusText { get; set; } = "Pending";
        public int? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovalRemarks { get; set; }
        public int? EntryBy { get; set; }
        public string? EntryByName { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalTransactionQty { get; set; }
    }

    public class StockInApprovalDetailItemDao
    {
        public int StockDetailId { get; set; }
        public int StockMasterId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;
        public string UOMName { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal TransactionQty { get; set; }
    }

    public class StockInApprovalDetailsResponseDao
    {
        public StockInApprovalQueueItemDao Master { get; set; } = new();
        public List<StockInApprovalDetailItemDao> Details { get; set; } = new();
    }

    public class StockInApprovalActionRequest
    {
        public int StockMasterId { get; set; }
        public string Action { get; set; } = string.Empty; // "Approve" or "Reject"
        public string? Remarks { get; set; }
    }
}
