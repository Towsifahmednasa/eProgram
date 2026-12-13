using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Stock
{
    public class StockPoFoWiseAllocationDao
    {
        public int PoFoAssignMasterId { get; set; }

        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;

        public DateTime? AllocationDate { get; set; }

        public int FieldForceUserId { get; set; }
        public string FieldForceUserName { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public int? EntryBy { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public int TotalItem { get; set; }
        public decimal TotalQty { get; set; }

        public List<StockPoFoWiseAllocationDetailDao> Details { get; set; } = new();
    }

    public class StockPoFoWiseAllocationDetailDao
    {
        public int PoFoAssignDetailId { get; set; }
        public int PoFoAssignMasterId { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;

        public int? UOMId { get; set; }
        public string UOM { get; set; } = string.Empty;

        public decimal CurrentStock { get; set; }      // Available stock in selected Area Office
        public decimal AssignQuantity { get; set; }    // Quantity allocated to PO / FO
    }
}
