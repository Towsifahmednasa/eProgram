namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class FieldForceDashboardListDao
    {
        public string GroupName { get; set; } = string.Empty;
        public int? StartingMonthId { get; set; }
        public int? ReportingCycleMonths { get; set; }
        public int TotalProvider { get; set; }
        public int TotalVisited { get; set; }
        public int UniqueVisited { get; set; }
        public int VisitPending { get; set; }
        public int UniqueVisitPending { get; set; }
    }
}
