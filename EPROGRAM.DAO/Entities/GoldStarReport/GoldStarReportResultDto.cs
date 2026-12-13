using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.GoldStarReport
{
    public class GoldStarReportProductColumnDao
    {
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public decimal ColumnTotal { get; set; }
        public decimal ColumnTotalValue { get; set; }
    }

    public class GoldStarReportRowDao
    {
        public long SL { get; set; }
        public string ThanaName { get; set; } = string.Empty;
        public decimal RowTotal { get; set; }
        public decimal RowTotalValue { get; set; }
        public Dictionary<string, decimal> Quantities { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> Values { get; set; } = new Dictionary<string, decimal>();
    }

    public class GoldStarReportResultDto
    {
        public List<GoldStarReportProductColumnDao> ProductColumns { get; set; } = new List<GoldStarReportProductColumnDao>();
        public List<GoldStarReportRowDao> Rows { get; set; } = new List<GoldStarReportRowDao>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public decimal GrandTotalQty { get; set; }
        public decimal GrandTotalValue { get; set; }
    }

    public class GoldStarDistrictItemDao
    {
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
    }

    public class GoldStarThanaItemDao
    {
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
    }

    public class GoldStarProductItemDao
    {
        public string Product { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
    }

    public class GoldStarSelectOptionDao
    {
        public string Value { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }

    public class GoldStarReportFilterDropdownsDto
    {
        public List<string> Offices { get; set; } = new List<string>();
        public List<string> Divisions { get; set; } = new List<string>();
        public List<GoldStarDistrictItemDao> Districts { get; set; } = new List<GoldStarDistrictItemDao>();
        public List<GoldStarThanaItemDao> Thanas { get; set; } = new List<GoldStarThanaItemDao>();
        public List<string> Products { get; set; } = new List<string>();
        public List<GoldStarProductItemDao> ProductItems { get; set; } = new List<GoldStarProductItemDao>();
        public List<GoldStarSelectOptionDao> Programs { get; set; } = new List<GoldStarSelectOptionDao>();
        public List<GoldStarSelectOptionDao> ProgramOfficers { get; set; } = new List<GoldStarSelectOptionDao>();
    }
}
