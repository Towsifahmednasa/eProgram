using System;

namespace EPROGRAM.DAO.Entities.Leave
{
    public class LeaveListDao
    {
        public int LeaveId { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserCode { get; set; }
        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public string? LoginName { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DurationDays { get; set; }
        public string? Reason { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? LeaveAddress { get; set; }
        public string? EmergencyContactNo { get; set; }
        public string? Comments { get; set; }
        public bool? IsDraft { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? CreatedAt { get; set; }

        public int? ApprovalStatusId { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? ApprovalStatusValue { get; set; }
        public bool? ApprovalStatusIsActive { get; set; }

        public int? AreaOfficeId { get; set; }
        public string? AreaOfficeName { get; set; }
        public int? RegionalOfficeId { get; set; }
        public string? RegionalOfficeName { get; set; }
        public int? DivisionalOfficeId { get; set; }
        public string? DivisionalOfficeName { get; set; }
    }
}
