namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardSalesRowDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public string OfficeCode { get; set; } = string.Empty;
        public string ProgramOfficerId { get; set; } = string.Empty;
        public string ProgramOfficer { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string Product { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal Amount { get; set; }
        public string Uom { get; set; } = string.Empty;
    }
}
