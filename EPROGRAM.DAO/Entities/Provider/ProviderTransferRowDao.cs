namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderTransferRowDao
    {
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public int ProgramId { get; set; }
        public int? ThanaId { get; set; }
        public string ThanaName { get; set; } = string.Empty;
        public int? DistrictId { get; set; }
        public string DistrictName { get; set; } = string.Empty;
        public int? DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;
        public int? AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int? RegionalOfficeId { get; set; }
        public string RegionalOfficeName { get; set; } = string.Empty;
        public int? DivisionalOfficeId { get; set; }
        public string DivisionalOfficeName { get; set; } = string.Empty;
    }
}
