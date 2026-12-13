using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderUserAssignApprovalQueueRowDao
    {
        public int ProviderUserAssignId { get; set; }
        public int? TrainingInfoMasterId { get; set; }
        public string? TrainingName { get; set; }
        public int ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public int ProviderId { get; set; }
        public string? ProviderCode { get; set; }
        public string? ProviderName { get; set; }
        public string? MobileNo { get; set; }
        public string? PresentAddress { get; set; }
        public string? ThanaName { get; set; }
        public string? DistrictName { get; set; }
        public string? DivisionName { get; set; }
        public string? LocationDisplay { get; set; }
        public string? TrainingStatus { get; set; } = "Passed";

        public int ProposedUserId { get; set; }
        public string? ProposedUserName { get; set; }
        public string? ProposedUserCode { get; set; }
        public string? ProposedUserDisplay { get; set; }

        public int? FinalUserId { get; set; }
        public string? Status { get; set; }
        public DateTime? EntryDateTime { get; set; }
    }

    public class ProviderUserAssignApprovalItemRequest
    {
        public int ProviderUserAssignId { get; set; }
        public int ProviderId { get; set; }
        public int ProgramId { get; set; }
        public int FinalUserId { get; set; }
    }

    public class ProviderUserAssignApprovalActionRequest
    {
        public List<ProviderUserAssignApprovalItemRequest> Items { get; set; } = new();
    }

    public class ProviderUserAssignRejectRequest
    {
        public int ProviderUserAssignId { get; set; }
        public string? Remarks { get; set; }
    }
}
