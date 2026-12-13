using System;

namespace EPROGRAM.DAO.Entities.Provider
{
    /// <summary>
    /// Represents an e-DMS or manually entered outlet detail row associated with a provider.
    /// </summary>
    public class ProviderOutletDetailDao
    {
        public int ProviderOutletDetailId { get; set; }
        public int ProviderId { get; set; }
        public string OutletCode { get; set; } = "";
        public string OutletName { get; set; } = "";
        public string OutletMarketName { get; set; } = "";
        public string DivisionName { get; set; } = "";
        public string DistrictName { get; set; } = "";
        public string ThanaName { get; set; } = "";
        public string OutletMobileNo { get; set; } = "";
        public DateTime? CreatedAt { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
    }
}

