using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.EdmsReport
{
    public class EdmsSummaryRawRowDao
    {
        public string SalesOffice { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
        public string Outlet { get; set; } = string.Empty;
        public string OutletMobile { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Product { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public decimal TotalVolume { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class ProductValueVolumeDto
    {
        public decimal Volume { get; set; }
        public decimal Value { get; set; }
    }

    public class EdmsSummaryMatrixRowDto
    {
        public string SalesOffice { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
        public string Outlet { get; set; } = string.Empty;
        public string OutletMobile { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public Dictionary<string, ProductValueVolumeDto> ProductValues { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public decimal HoldingProductValue { get; set; }
        public decimal ElProductValue { get; set; }
        public decimal TotalRowVolume { get; set; }
        public decimal TotalRowValue { get; set; }
    }

    public class EdmsSummaryMatrixResponseDto
    {
        public List<string> Products { get; set; } = new();
        public List<EdmsSummaryMatrixRowDto> Rows { get; set; } = new();
        public int TotalCount { get; set; }
        public Dictionary<string, ProductValueVolumeDto> ColumnGrandTotals { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public decimal GrandTotalHoldingProductValue { get; set; }
        public decimal GrandTotalElProductValue { get; set; }
        public decimal OverallGrandTotalVolume { get; set; }
        public decimal OverallGrandTotalValue { get; set; }
    }
}
