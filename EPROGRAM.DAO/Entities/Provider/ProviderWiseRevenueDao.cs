namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderWiseRevenueDao
    {
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int? ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public int? DivisionalOfficeId { get; set; }
        public string DivisionalOfficeName { get; set; } = string.Empty;
        public int? RegionalOfficeId { get; set; }
        public string RegionalOfficeName { get; set; } = string.Empty;
        public int? AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public decimal EPharmaRevenue { get; set; }
        public decimal ESalesRevenue { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
