using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Stock
{
    public class StockAllocationDao
    {
        public int MaterialAssignMasterId { get; set; }

        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;

        public DateTime? AllocationDate { get; set; }

        public int UserId { get; set; }
        public string FieldForceUserName { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public int? EntryBy { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public int TotalItem { get; set; }
        public decimal TotalQty { get; set; }

        public List<StockAllocationDetailDao> Details { get; set; } = new();
    }

    public class StockAllocationDetailDao
    {
        public int MaterialAssignDetailId { get; set; }
        public int MaterialAssignMasterId { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public int? UOMId { get; set; }
        public string UOM { get; set; } = string.Empty;

        public decimal AvailableQty { get; set; }      // UI show
        public decimal AssignQuantity { get; set; }    // user input
    }

    public class FieldForceUserDao
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class AreaOfficeDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
    }
}
