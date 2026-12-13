using System;

namespace EPROGRAM.DAO.Entities.ChecklistResponse
{
    public class POWiseVisitSummaryPopupDao
    {
        public int SubmissionId { get; set; }
        public int ProviderId { get; set; }
        public int ProgramId { get; set; }
        public string ProgramShortName { get; set; } = string.Empty;
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string PresentAddress { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Upazila { get; set; } = string.Empty;
        public string UnionName { get; set; } = string.Empty;
        public int? DivisionId { get; set; }
        public int? DistrictId { get; set; }
        public int? ThanaId { get; set; }
        public string WardOrMarket { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public DateTime? SubmittedAt { get; set; }
        public string Address { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string SetName { get; set; } = string.Empty;
        public int? AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int? RegionalOfficeId { get; set; }
        public string RegionalOfficeName { get; set; } = string.Empty;
        public int? DivisionalOfficeId { get; set; }
        public string DivisionalOfficeName { get; set; } = string.Empty;
    }
}
