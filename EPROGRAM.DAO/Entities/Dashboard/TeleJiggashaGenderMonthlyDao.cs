namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class TeleJiggashaGenderMonthlyDao
    {
        public string MonthLabel { get; set; } = string.Empty;
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public int TotalCount { get; set; }
    }
}
