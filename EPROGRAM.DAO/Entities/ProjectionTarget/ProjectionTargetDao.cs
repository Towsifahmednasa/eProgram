using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ProjectionTarget
{
    public class ProjectionTargetDao
    {
        public int ProjectionTargetMasterId { get; set; }

        public int FinancialYearId { get; set; }
        public string FinancialYearName { get; set; } = string.Empty;
        public DateTime? FinancialYearStartDate { get; set; }
        public DateTime? FinancialYearEndDate { get; set; }

        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal YearlyTarget { get; set; }

        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        public List<ProjectionTargetDetailDao> Details { get; set; } = new();
    }

    public class ProjectionTargetListDao
    {
        public int ProjectionTargetMasterId { get; set; }
        public int FinancialYearId { get; set; }
        public string FinancialYearName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal YearlyTarget { get; set; }
        public int MonthSequence { get; set; }
        public int MonthNo { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal TargetQty { get; set; }
        public decimal TargetAmount { get; set; }
    }

    public class ProjectionTargetDetailDao
    {
        public int ProjectionTargetDetailId { get; set; }
        public int ProjectionTargetMasterId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string BaseUnit { get; set; } = string.Empty;
        public decimal UnitPriceTP { get; set; }
        public int MonthSequence { get; set; }
        public int MonthNo { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public DateTime? MonthStartDate { get; set; }
        public decimal TargetQty { get; set; }
        public decimal TargetAmount { get; set; }
    }

    public class FinancialYearDDLDao
    {
        public int FinancialYearId { get; set; }
        public string FinancialYearName { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class ProjectionProductDDLDao
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string BaseUOM { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
    }
}
