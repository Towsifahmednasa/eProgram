namespace EPROGRAM.DAO.Entities.TourPlan
{
    public class TourPlanListDao
    {
        public int TourPlanId { get; set; }
        public int UserId { get; set; }
        public string UserCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string DesignationName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public int PlanYear { get; set; }
        public int PlanMonth { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
        public int? AreaOfficeId { get; set; }
        public string? AreaOfficeName { get; set; }
        public int? RegionalOfficeId { get; set; }
        public string? RegionalOfficeName { get; set; }
        public int? DivisionalOfficeId { get; set; }
        public string? DivisionalOfficeName { get; set; }
    }
}
