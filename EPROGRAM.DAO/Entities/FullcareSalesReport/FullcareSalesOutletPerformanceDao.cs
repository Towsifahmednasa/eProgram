namespace EPROGRAM.DAO.Entities.FullcareSalesReport
{
    public class FullcareSalesOutletPerformanceDao
    {
        public string OutletType { get; set; } = string.Empty;
        public int Outlets { get; set; }
        public int EffectiveCall { get; set; }
        public int VolumeSold { get; set; }
    }
}
