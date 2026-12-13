namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class TeleJiggashaMessagingStatusDao
    {
        public int MessagingStatusId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string TypeOfSMSName { get; set; } = string.Empty;
        public string ContentOfSMS { get; set; } = string.Empty;
        public int MessageCount { get; set; }
        public int NoOfPerson { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int? Year { get; set; }
    }
}
