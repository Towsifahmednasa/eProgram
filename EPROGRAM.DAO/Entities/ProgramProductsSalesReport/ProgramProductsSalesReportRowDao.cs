namespace EPROGRAM.DAO.Entities.ProgramProductsSalesReport
{
    public class ProgramProductsSalesReportRowDao
    {
        public long SL { get; set; }
        public string Office { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int POSalesQuantity { get; set; }
        public int OtherSalesQuantity { get; set; }
        public int TotalSalesQuantity { get; set; }
    }
}
