using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardDataDao
    {
        public MainDashboardSummaryDao Summary { get; set; } = new MainDashboardSummaryDao();
        public List<MainDashboardProgramTabDao> ProgramTabs { get; set; } = new List<MainDashboardProgramTabDao>();
        public List<MainDashboardBlueStarAreaDistrictDao> BlueStarAreaDistrictRows { get; set; } = new List<MainDashboardBlueStarAreaDistrictDao>();
        public List<MainDashboardDropoutAreaOfficeDao> DropoutAreaRows { get; set; } = new List<MainDashboardDropoutAreaOfficeDao>();
        public List<MainDashboardTrainingAreaOfficeDao> BasicTrainingAreaRows { get; set; } = new List<MainDashboardTrainingAreaOfficeDao>();
        public List<MainDashboardTrainingAreaOfficeDao> RefresherTrainingAreaRows { get; set; } = new List<MainDashboardTrainingAreaOfficeDao>();
        public List<MainDashboardLabelValueDao> BlueStarActiveAreaRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> GreenStarActiveAreaRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> GreenStarProviderGrowthRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> GreenStarBasicTrainingCompletionRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> GreenStarRefresherTrainingCompletionRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardGreenStarGsersTrendDao> GreenStarGsersTrendRows { get; set; } = new List<MainDashboardGreenStarGsersTrendDao>();
        public List<MainDashboardGreenStarServiceComparisonDao> GreenStarServiceComparisonRows { get; set; } = new List<MainDashboardGreenStarServiceComparisonDao>();
        public List<MainDashboardDropoutComparisonDao> GreenStarDropoutComparisonRows { get; set; } = new List<MainDashboardDropoutComparisonDao>();
        public List<MainDashboardVisitedNonVisitedDao> GreenStarOutletCoverageRows { get; set; } = new List<MainDashboardVisitedNonVisitedDao>();
        public List<MainDashboardMonthYearCompareDao> GreenStarSalesVolumeRows { get; set; } = new List<MainDashboardMonthYearCompareDao>();
        public List<MainDashboardLabelValueDao> GreenStarSignboardStatusRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> PinkStarProviderStatusRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardTargetAchievementDao> PinkStarTrainingStatusRows { get; set; } = new List<MainDashboardTargetAchievementDao>();
        public List<MainDashboardTrainingAreaOfficeDao> PinkStarTrainedAreaRows { get; set; } = new List<MainDashboardTrainingAreaOfficeDao>();
        public List<MainDashboardVisitedNonVisitedDao> PinkStarEffectiveVisitRows { get; set; } = new List<MainDashboardVisitedNonVisitedDao>();
        public List<MainDashboardVisitedNonVisitedDao> PinkStarPoFoVisitRows { get; set; } = new List<MainDashboardVisitedNonVisitedDao>();
        public List<MainDashboardTargetAchievementDao> PinkStarFcVisitRows { get; set; } = new List<MainDashboardTargetAchievementDao>();
        public List<MainDashboardLabelValueDao> PinkStarActiveAreaRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> PinkStarActiveRegionRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardTrainingAreaOfficeDao> RoseStarTrainedAreaRows { get; set; } = new List<MainDashboardTrainingAreaOfficeDao>();
        public List<MainDashboardTargetAchievementDao> RoseStarBasicTrainingRows { get; set; } = new List<MainDashboardTargetAchievementDao>();
        public List<MainDashboardTargetAchievementDao> RoseStarRefresherTrainingRows { get; set; } = new List<MainDashboardTargetAchievementDao>();
        public List<MainDashboardLabelValueDao> RoseStarActiveAreaRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> RoseStarActiveDistrictRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardTargetAchievementDao> RoseStarVisitRows { get; set; } = new List<MainDashboardTargetAchievementDao>();
        public List<MainDashboardVisitedNonVisitedDao> RoseStarPoFoVisitRows { get; set; } = new List<MainDashboardVisitedNonVisitedDao>();
        public List<MainDashboardGmpMonthlySummaryDao> RoseStarGmpMonthlyRows { get; set; } = new List<MainDashboardGmpMonthlySummaryDao>();
        public List<MainDashboardSalesRowDao> BlueStarSalesRows { get; set; } = new List<MainDashboardSalesRowDao>();
        public List<MainDashboardMonthYearCompareDao> BlueStarSalesRevenueRows { get; set; } = new List<MainDashboardMonthYearCompareDao>();
        public List<MainDashboardBlueStarMonthlyServiceTrendDao> BlueStarMonthlyServiceTrendRows { get; set; } = new List<MainDashboardBlueStarMonthlyServiceTrendDao>();
        public List<MainDashboardMonthYearCompareDao> PinkStarSalesRevenueRows { get; set; } = new List<MainDashboardMonthYearCompareDao>();
        public List<MainDashboardTargetAchievementDao> PinkStarSalesIudRows { get; set; } = new List<MainDashboardTargetAchievementDao>();
        public List<MainDashboardTargetAchievementDao> PinkStarSalesImplantRows { get; set; } = new List<MainDashboardTargetAchievementDao>();
        public List<MainDashboardMonthYearCompareDao> RoseStarSalesRevenueRows { get; set; } = new List<MainDashboardMonthYearCompareDao>();
        public List<MainDashboardLabelValueDao> ClinicPharmacyClinicClientRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> ClinicPharmacyClinicRevenueRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardMonthClinicClientDao> ClinicPharmacyMonthlyClientRows { get; set; } = new List<MainDashboardMonthClinicClientDao>();
        public List<MainDashboardMonthClinicRevenueDao> ClinicPharmacyMonthlyRevenueRows { get; set; } = new List<MainDashboardMonthClinicRevenueDao>();
        public List<MainDashboardMonthPurchaseSalesDao> ClinicPharmacyPurchaseSalesRows { get; set; } = new List<MainDashboardMonthPurchaseSalesDao>();
        public List<MainDashboardMonthSalesMarginDao> ClinicPharmacySalesMarginRows { get; set; } = new List<MainDashboardMonthSalesMarginDao>();
        public List<MainDashboardLabelValueDao> ClinicPharmacySmcRevenueCompositionRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> ClinicPharmacyNiltaraRevenueCompositionRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> ClinicPharmacySmcServiceVolumeRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> ClinicPharmacyNiltaraServiceVolumeRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardLabelValueDao> ClinicPharmacyRevenueShareRows { get; set; } = new List<MainDashboardLabelValueDao>();
        public List<MainDashboardChartRowDao> ClinicPharmacyIncomeToCostRows { get; set; } = new List<MainDashboardChartRowDao>();
        public List<MainDashboardStockRiskRowDao> ClinicPharmacyStockRiskRows { get; set; } = new List<MainDashboardStockRiskRowDao>();
        public MainDashboardClinicSummaryDao ClinicPharmacyDarussalamSummary { get; set; } = new MainDashboardClinicSummaryDao();
        public MainDashboardClinicSummaryDao ClinicPharmacyMohammadpurSummary { get; set; } = new MainDashboardClinicSummaryDao();
        public MainDashboardClinicSummaryDao ClinicPharmacyNiltaraSummary { get; set; } = new MainDashboardClinicSummaryDao();
        public List<MainDashboardChartRowDao> ChartRows { get; set; } = new List<MainDashboardChartRowDao>();
        public List<MainDashboardTableRowDao> TableRows { get; set; } = new List<MainDashboardTableRowDao>();
    }
}

