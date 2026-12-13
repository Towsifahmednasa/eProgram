namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class TeleJiggashaMonthlyCallStatusDao
    {
        public string MonthLabel { get; set; } = string.Empty;
        public int MaleCounselor { get; set; }
        public int FemaleCounselor { get; set; }
        public int TotalCalls { get; set; }
        public int InboundCalls { get; set; }
        public int OutboundCalls { get; set; }
    }
}
