using System;

namespace EPROGRAM.DAO.Entities.ProviderMaterialDistribution
{
    public class ProviderMaterialDistributionSummaryReportDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int FieldForceUserId { get; set; }
        public string FieldForceUserName { get; set; } = string.Empty;
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string ProviderMobileNo { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SAPProductCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string UOMName { get; set; } = string.Empty;
        public int DistributionCount { get; set; }
        public decimal TotalDistributedQty { get; set; }
    }

    public class ProviderMaterialDistributionSummaryReportFilterDao
    {
        public int? AreaOfficeId { get; set; }
        public int? FieldForceUserId { get; set; }
        public int? ProviderId { get; set; }
        public int? ProductCategoryId { get; set; }
        public int? ProductId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
