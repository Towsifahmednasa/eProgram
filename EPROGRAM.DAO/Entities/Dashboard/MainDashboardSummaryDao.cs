namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardSummaryDao
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public int TotalCards { get; set; }
        public int TotalCharts { get; set; }
        public int TotalTables { get; set; }
        public int? ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public int ActiveProviderCount { get; set; }
        public int CurrentActiveProviderCount { get; set; }
        public int NewEnrollCount { get; set; }
        public int TotalVisits { get; set; }
        public int UniqueVisited { get; set; }
        public int MultipleVisitProviders { get; set; }
        public int TotalDropoutProviders { get; set; }
        public int ClinicPharmacyTotalClients { get; set; }
        public decimal ClinicPharmacyTotalRevenue { get; set; }
        public decimal ClinicPharmacyProductPurchase { get; set; }
        public decimal ClinicPharmacySalesProceeds { get; set; }
        public decimal ClinicPharmacySalesMargin { get; set; }
        public decimal ClinicPharmacyCashInHand { get; set; }
        public int ClinicPharmacyOutOfStockItems { get; set; }
    }
}
