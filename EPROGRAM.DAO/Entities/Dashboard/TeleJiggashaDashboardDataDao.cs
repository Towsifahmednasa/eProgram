using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class TeleJiggashaDashboardDataDao
    {
        public TeleJiggashaDashboardOverviewDao Overview { get; set; } = new TeleJiggashaDashboardOverviewDao();
        public List<TeleJiggashaMonthlyCallStatusDao> MonthlyCallStatus { get; set; } = new List<TeleJiggashaMonthlyCallStatusDao>();
        public List<TeleJiggashaCategorySummaryDao> CallerGenderSummary { get; set; } = new List<TeleJiggashaCategorySummaryDao>();
        public List<TeleJiggashaGenderMonthlyDao> CallerGenderMonthly { get; set; } = new List<TeleJiggashaGenderMonthlyDao>();
        public List<TeleJiggashaCategorySummaryDao> MaritalStatusSummary { get; set; } = new List<TeleJiggashaCategorySummaryDao>();
        public List<TeleJiggashaMaritalMonthlyDao> MaritalStatusMonthly { get; set; } = new List<TeleJiggashaMaritalMonthlyDao>();
        public List<TeleJiggashaCategorySummaryDao> EducationLevelSummary { get; set; } = new List<TeleJiggashaCategorySummaryDao>();
        public List<TeleJiggashaCategorySummaryDao> OccupationSummary { get; set; } = new List<TeleJiggashaCategorySummaryDao>();
        public List<TeleJiggashaCategorySummaryDao> AreaOfCounselingRows { get; set; } = new List<TeleJiggashaCategorySummaryDao>();
        public List<TeleJiggashaCategorySummaryDao> AgeCategorySummary { get; set; } = new List<TeleJiggashaCategorySummaryDao>();
        public List<TeleJiggashaCategorySummaryDao> CounselorSelectionSummary { get; set; } = new List<TeleJiggashaCategorySummaryDao>();
        public List<TeleJiggashaMessagingStatusDao> MessagingStatusRows { get; set; } = new List<TeleJiggashaMessagingStatusDao>();
        public List<TeleJiggashaNetworkWiseOutboundSurveyDao> NetworkWiseOutboundSurveyRows { get; set; } = new List<TeleJiggashaNetworkWiseOutboundSurveyDao>();
        public List<TeleJiggashaCallStatusPregnantWomenDao> CallStatusPregnantWomenRows { get; set; } = new List<TeleJiggashaCallStatusPregnantWomenDao>();
    }
}
