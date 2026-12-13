namespace EPROGRAM.DAO.Entities.Provider
{
    public class ApprovedProviderWithCodeDao
    {
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = "";
        public string ProviderName { get; set; } = "";
        public string MobileNo { get; set; } = "";
        public string PresentAddress { get; set; } = "";
        public int? ProgramId { get; set; }
        public string ProgramName { get; set; } = "";
        public string ThanaName { get; set; } = "";
        public string DistrictName { get; set; } = "";
        public string DivisionName { get; set; } = "";
    }
}
