namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardStockRiskRowDao
    {
        public string Product { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
