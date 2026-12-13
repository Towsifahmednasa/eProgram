namespace EPROGRAM.DAO.Entities.MessagingStatusTelejiggasha
{
    public class MessagingStatusTelejiggashaListRowDao
    {
        public int MessagingStatusTelejiggashaId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string TypeOfSMSName { get; set; } = string.Empty;
        public string ContentOfSMS { get; set; } = string.Empty;
        public string MonthName { get; set; } = string.Empty;
        public int? Year { get; set; }
        public int? MessageCount { get; set; }
    }
}

