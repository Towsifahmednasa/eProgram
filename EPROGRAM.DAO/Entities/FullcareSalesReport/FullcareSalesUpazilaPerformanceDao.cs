namespace EPROGRAM.DAO.Entities.FullcareSalesReport
{
    public class FullcareSalesUpazilaPerformanceDao
    {
        public long SL { get; set; }
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Upazila { get; set; } = string.Empty;
        public int BlueStar { get; set; }
        public int GreenStar { get; set; }
        public int Others { get; set; }
        public int TotalVolume { get; set; }
    }
}
