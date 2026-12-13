namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardVisitedNonVisitedDao
    {
        public string Label { get; set; } = string.Empty;
        public string AreaOfficeName { get; set; } = string.Empty;
        public int VisitedCount { get; set; }
        public int NonVisitedCount { get; set; }
        public int TotalProviderCount { get; set; }
        public int SingleVisitCount { get; set; }
        public int MultipleVisitCount { get; set; }
    }
}
