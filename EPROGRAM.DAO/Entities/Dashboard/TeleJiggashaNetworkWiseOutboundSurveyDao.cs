namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class TeleJiggashaNetworkWiseOutboundSurveyDao
    {
        public int NetworkWiseOutboundSurveyId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public int? SampleSize { get; set; }
        public string ObjectiveOfSurvey { get; set; } = string.Empty;
        public string Findings { get; set; } = string.Empty;
        public string MonthName { get; set; } = string.Empty;
        public int? Year { get; set; }
    }
}
