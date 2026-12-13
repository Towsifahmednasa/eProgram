using System;

namespace EPROGRAM.DAO.Entities.Provider
{
    /// <summary>
    /// Row entity for the Provider Report Detail listing and export.
    /// </summary>
    public class ProviderReportDetailDao
    {
        public int ProviderId { get; set; }
        public int ProviderOutletDetailId { get; set; }
        public string SalesOffice { get; set; } = "";
        public string PofName { get; set; } = "";
        public string ThanaName { get; set; } = "";
        public string DistMarketName { get; set; } = "";
        public string DistOutletName { get; set; } = "";
        public string DistOutletMobile { get; set; } = "";
        public string Code { get; set; } = "";
        public DateTime? EnrolledDate { get; set; }
        public DateTime? DropDate { get; set; }
        public string DropReason { get; set; } = "";
        public bool IsActive { get; set; }
    }
}

