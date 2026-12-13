using System;

namespace EPROGRAM.DAO.Entities.ChecklistResponse
{
    public class ChecklistResponseReportDao
    {
        public int SubmissionId { get; set; }
        public int ProviderId { get; set; }

        public string Code { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string AreaName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string ThanaName { get; set; } = string.Empty;
        public string UnionName { get; set; } = string.Empty;
        public string MarketText { get; set; } = string.Empty;
        public string AddressText { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string FieldForceName { get; set; } = string.Empty;

        public int? DivisionId { get; set; }
        public int? DistrictId { get; set; }
        public int? ThanaId { get; set; }
        public int? AreaOfficeId { get; set; }
        public int? RegionalOfficeId { get; set; }
        public int? DivisionalOfficeId { get; set; }
        public int? UserId { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }
}
