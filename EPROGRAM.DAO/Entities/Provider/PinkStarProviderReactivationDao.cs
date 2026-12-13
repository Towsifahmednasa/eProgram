using System;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class PinkStarInactiveProviderRowDao
    {
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string PresentAddress { get; set; } = string.Empty;
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public int? ThanaId { get; set; }
        public string ThanaName { get; set; } = string.Empty;
        public int? DistrictId { get; set; }
        public string DistrictName { get; set; } = string.Empty;
        public int? AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string InactiveReason { get; set; } = string.Empty;
        public DateTime? InactiveDateTime { get; set; }
        public bool IsDropout { get; set; }
        public string DropoutRemarks { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
    }

    public class PinkStarProviderReactivationRequestDao
    {
        public int ProviderId { get; set; }
        public DateTime ReactivationDate { get; set; } = DateTime.Now;
        public string ReactivationReason { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }

    public class PinkStarProviderReactivationLogDao
    {
        public int ReactivationLogId { get; set; }
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public int ProgramId { get; set; }
        public bool PreviousStatus { get; set; }
        public bool NewStatus { get; set; }
        public DateTime? DropoutDate { get; set; }
        public string DropoutReason { get; set; } = string.Empty;
        public DateTime ReactivationDate { get; set; }
        public string ReactivationReason { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public int ReactivatedBy { get; set; }
        public string ReactivatedByName { get; set; } = string.Empty;
        public DateTime ReactivatedDateTime { get; set; }
    }
}
