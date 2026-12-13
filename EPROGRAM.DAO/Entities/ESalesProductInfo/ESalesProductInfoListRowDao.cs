using System;

namespace EPROGRAM.DAO.Entities.ESalesProductInfo
{
    public class ESalesProductInfoListRowDao
    {
        public int ProductMaterialInfoIntrigrationId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string BaseUnit { get; set; } = string.Empty;
        public string SalesUnit { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public decimal? TPPrice { get; set; }
        public decimal? MRPPrice { get; set; }
        public string PackSize { get; set; } = string.Empty;
        public string ShippingCartonSize { get; set; } = string.Empty;
        public decimal? PerUnitCOGSPrice { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public DateTime? EntryDate { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal? Convertion { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Variant { get; set; } = string.Empty;
        public string ProductCategory { get; set; } = string.Empty;
    }
}
