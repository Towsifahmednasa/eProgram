namespace EPROGRAM.DAO.Entities.Attendance
{
    public class ApprovalStatusDao
    {
        public int ApprovalStatusId { get; set; }
        public string WebApprovalStatus { get; set; } = string.Empty;
        public string ApprovalStatusValue { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
