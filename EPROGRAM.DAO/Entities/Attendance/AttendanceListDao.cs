using System;

namespace EPROGRAM.DAO.Entities.Attendance
{
    public class AttendanceListDao
    {
        public int AttendanceId { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserCode { get; set; }
        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public DateTime? PunchInTime { get; set; }
        public string? PInLat { get; set; }
        public string? PInLog { get; set; }
        public string? POutRemarks { get; set; }
        public DateTime? PunchOutTime { get; set; }
        public string? POutLat { get; set; }
        public string? POutLog { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public DateTime? PINCreatedDateTime { get; set; }
        public DateTime? POUTCreatedDateTime { get; set; }
        public int? ApprovalStatusId { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? ApprovalStatusValue { get; set; }
        public int? ShiftId { get; set; }
        public int? UserRoleId { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? AttType { get; set; }
        public string? AttAddress { get; set; }
        public string? InAddress { get; set; }
        public string? OutAddress { get; set; }
        public string? Image { get; set; }
        public string? PunchOutImage { get; set; }
    }
}
