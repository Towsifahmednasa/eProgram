using System;

namespace EPROGRAM.DAO.Entities.EPharmaInfo
{
    public class EPharmaInfoListRowDao
    {
        public string ProviderCode { get; set; } = string.Empty;
        public DateTime? SalesDate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? SalesAmount { get; set; }
    }
}
