using System;

namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class SignboardStatusDetailDao
    {
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string SignboardStatus { get; set; } = string.Empty;
        public string AssessmentDate { get; set; } = string.Empty;
        public DateTime? SubmittedDate { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string ThanaName { get; set; } = string.Empty;
        public string PresentAddress { get; set; } = string.Empty;
        public string Outlet { get; set; } = string.Empty;
        public string WardOrMarket { get; set; } = string.Empty;
        public string SubmittedBy { get; set; } = string.Empty;
        public int SubmissionId { get; set; }
    }
}
