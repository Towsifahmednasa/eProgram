using System;

namespace EPROGRAM.DAO.Entities.EdmsReport
{
    public class EdmsDetailsReportRowDao
    {
        public int SalesSalesInfoId { get; set; }
        public DateTime? MemoDate { get; set; }
        public string OfficeCode { get; set; } = string.Empty;
        public string Office { get; set; } = string.Empty;
        public string TerritoryCode { get; set; } = string.Empty;
        public string Territory { get; set; } = string.Empty;
        public string SoId { get; set; } = string.Empty;
        public string So { get; set; } = string.Empty;
        public string SoSapEmpCode { get; set; } = string.Empty;
        public string ProgramOfficer { get; set; } = string.Empty;
        public string ProgramOfficerId { get; set; } = string.Empty;
        public string Product { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public decimal? Qty { get; set; }
        public decimal? Value { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string OutletId { get; set; } = string.Empty;
        public string OutletName { get; set; } = string.Empty;
        public string ProgramSales { get; set; } = string.Empty;
        public string SystemName { get; set; } = string.Empty;
        public string ProviderType { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
        public int? OtherSales { get; set; }
    }
}
