using System;

namespace EPROGRAM.DAO.Entities.ApprovalManagement
{
    public class ProviderDropoutApprovalQueueRowDao
    {
        public int DropoutRequestId { get; set; }
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public int DropoutReasonId { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string ApprovalStatus { get; set; } = string.Empty;
        public int RequestedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int CurrentStep { get; set; }
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string MobileNoNorm { get; set; } = string.Empty;
        public string NID { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int NetworkId { get; set; }
        public int ProviderTypeId { get; set; }
        public string EmpType { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string PresentAddress { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Upazila { get; set; } = string.Empty;
        public string UnionName { get; set; } = string.Empty;
        public int DivisionId { get; set; }
        public int DistrictId { get; set; }
        public int UpazilaId { get; set; }
        public int UnionId { get; set; }
        public string WardOrMarket { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string RequestedByUserName { get; set; } = string.Empty;
        public string DropoutReason { get; set; } = string.Empty;
        public string Step1ApproverName { get; set; } = string.Empty;
        public DateTime? Step1ActionAt { get; set; }
        public string Step2ApproverName { get; set; } = string.Empty;
        public bool CanApprove { get; set; }
    }
}
