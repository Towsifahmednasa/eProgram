using System;

namespace EPROGRAM.DAO.Entities.ChecklistProvider
{
    public class ChecklistProviderDao
    {
        public int ProviderId { get; set; }
        public int ProgramId { get; set; }
        public DateTime? BasicTrainingDate { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string MobileNoNorm { get; set; } = string.Empty;
        public string NID { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? NetworkId { get; set; }
        public int? ProviderTypeId { get; set; }
        public string EmpType { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string PresentAddress { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Upazila { get; set; } = string.Empty;
        public string UnionName { get; set; } = string.Empty;
        public int? DivisionId { get; set; }
        public int? DistrictId { get; set; }
        public int? UpazilaId { get; set; }
        public int? UnionId { get; set; }
        public string WardOrMarket { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string AreaOfficeName { get; set; } = string.Empty;
        public string LastSubmittedAt { get; set; } = string.Empty;
        public string Outlet { get; set; } = string.Empty;
    }
}
