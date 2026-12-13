namespace EPROGRAM.DAO.Entities.Provider
{
    /// <summary>
    /// Row entity for the Provider Report Summary listing and export.
    /// </summary>
    public class ProviderReportSummaryDao
    {
        public int AreaOfficeId { get; set; }
        public string SalesOffice { get; set; } = "";
        public int UserId { get; set; }
        public string PofName { get; set; } = "";
        public int ThanaId { get; set; }
        public string ThanaName { get; set; } = "";
        public int ActiveProvider { get; set; }
        public int VisitedProvider { get; set; }
        public int TotalVisit { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal Cyp { get; set; }
    }
}

