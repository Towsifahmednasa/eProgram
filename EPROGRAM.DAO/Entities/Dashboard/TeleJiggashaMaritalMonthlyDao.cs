namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class TeleJiggashaMaritalMonthlyDao
    {
        public string MonthLabel { get; set; } = string.Empty;
        public int MarriedCount { get; set; }
        public int UnmarriedCount { get; set; }
        public int NoResponseCount { get; set; }
        public int TotalCount { get; set; }
    }
}
