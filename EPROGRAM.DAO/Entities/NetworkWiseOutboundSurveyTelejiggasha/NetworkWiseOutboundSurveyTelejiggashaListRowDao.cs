namespace EPROGRAM.DAO.Entities.NetworkWiseOutboundSurveyTelejiggasha
{
    public class NetworkWiseOutboundSurveyTelejiggashaListRowDao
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
