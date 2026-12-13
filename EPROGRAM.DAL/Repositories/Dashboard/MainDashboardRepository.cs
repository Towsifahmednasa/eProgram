using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Repositories.Dashboard
{
    public class MainDashboardRepository
    {
        public MainDashboardDataDao GetDashboardData(int loginUserId, int? programId, DateTime? fromDate, DateTime? toDate, int? bspRegionalOfficeId = null, int? bspAreaOfficeId = null, int? bspDistrictId = null, int? bspThanaId = null)
        {
            List<MainDashboardProgramTabDao> tabs = GetProgramTabsForUser(loginUserId);
            string selectedProgramName = programId.HasValue
                ? tabs.Find(x => x.ProgramId == programId.Value)?.ProgramName ?? string.Empty
                : (tabs.Count > 0 ? tabs[0].ProgramName : string.Empty);
            bool isBlueStar = IsBlueStarProgram(selectedProgramName);
            bool isGreenStar = IsGreenStarProgram(selectedProgramName);
            bool isPinkStar = IsPinkStarProgram(selectedProgramName);
            bool isRoseStar = IsRoseStarProgram(selectedProgramName);
            bool isClinicPharmacy = IsClinicPharmacyProgram(selectedProgramName);

            int activeProviderCount = GetActiveProviderCount(programId, fromDate, toDate);
            int currentActiveProviderCount = GetCurrentActiveProviderCount(programId);
            int newEnrollCount = GetSingleCount("sp_ProgramWiseNewEnrollCount_Dashboard", "NewEnrollCount", programId, fromDate, toDate);
            var visitStats = GetUniqueVisitedCounts(programId, fromDate, toDate);
            int dropoutCount = GetSingleCount("sp_GET_TotalDropoutProviders_Dashboard", "TotalDropoutProviders", programId, fromDate, toDate);
            int clinicPharmacyTotalClients = isClinicPharmacy
                ? GetClinicPharmacyTotalClients(fromDate, toDate)
                : 0;
            decimal clinicPharmacyTotalRevenue = isClinicPharmacy
                ? GetClinicPharmacyTotalRevenue(fromDate, toDate)
                : 0m;
            decimal clinicPharmacyProductPurchase = isClinicPharmacy
                ? GetClinicPharmacyProductPurchase(fromDate, toDate)
                : 0m;
            decimal clinicPharmacySalesProceeds = isClinicPharmacy
                ? GetClinicPharmacySalesProceeds(fromDate, toDate)
                : 0m;
            decimal clinicPharmacySalesMargin = isClinicPharmacy
                ? GetClinicPharmacySalesMargin(fromDate, toDate)
                : 0m;
            decimal clinicPharmacyCashInHand = isClinicPharmacy
                ? GetClinicPharmacyCashInHand(fromDate, toDate)
                : 0m;
            int clinicPharmacyOutOfStockItems = isClinicPharmacy
                ? GetClinicPharmacyOutOfStockItems(fromDate, toDate)
                : 0;
            List<MainDashboardBlueStarAreaDistrictDao> blueStarAreaDistrictRows = isBlueStar
                ? GetBlueStarAreaDistrictRows(programId, fromDate, toDate, bspRegionalOfficeId, bspAreaOfficeId, bspDistrictId, bspThanaId)
                : new List<MainDashboardBlueStarAreaDistrictDao>();
            List<MainDashboardDropoutAreaOfficeDao> dropoutAreaRows = isBlueStar
                ? GetDropoutAreaRows(programId, fromDate, toDate)
                : new List<MainDashboardDropoutAreaOfficeDao>();
            List<MainDashboardTrainingAreaOfficeDao> basicTrainingAreaRows = isBlueStar
                ? GetBasicTrainingAreaRows(programId, fromDate, toDate)
                : new List<MainDashboardTrainingAreaOfficeDao>();
            List<MainDashboardTrainingAreaOfficeDao> refresherTrainingAreaRows = isBlueStar
                ? GetRefresherTrainingAreaRows(programId, fromDate, toDate)
                : new List<MainDashboardTrainingAreaOfficeDao>();
            List<MainDashboardSalesRowDao> blueStarSalesRows = isBlueStar
                ? GetBlueStarSalesRows(fromDate, toDate)
                : new List<MainDashboardSalesRowDao>();
            List<MainDashboardMonthYearCompareDao> blueStarSalesRevenueRows = isBlueStar
                ? GetSalesRevenueRows("sp_GET_BlueStarSalesRevenueLastYearVsCurrentYear_Dashboard", fromDate, toDate, null)
                : new List<MainDashboardMonthYearCompareDao>();
            List<MainDashboardBlueStarMonthlyServiceTrendDao> blueStarMonthlyServiceTrendRows = isBlueStar
                ? GetBlueStarMonthlyServiceTrendRows(programId, fromDate, toDate)
                : new List<MainDashboardBlueStarMonthlyServiceTrendDao>();
            List<MainDashboardLabelValueDao> blueStarActiveAreaRows = isBlueStar
                ? GetActiveProvidersByAreaOfficeRows("sp_GET_BlueStarActiveProvidersByAreaOffice_Dashboard")
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> greenStarActiveAreaRows = isGreenStar
                ? GetActiveProvidersByAreaOfficeRows("sp_GET_GreenStarActiveProvidersByAreaOffice_Dashboard")
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> greenStarProviderGrowthRows = isGreenStar
                ? GetGreenStarProviderGrowthRows(programId, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> greenStarBasicTrainingCompletionRows = isGreenStar
                ? GetGreenStarBasicTrainingCompletionRows(programId, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> greenStarRefresherTrainingCompletionRows = isGreenStar
                ? GetGreenStarRefresherTrainingCompletionRows(programId, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardGreenStarGsersTrendDao> greenStarGsersTrendRows = isGreenStar
                ? GetGreenStarGsersTrendRows(programId, fromDate, toDate)
                : new List<MainDashboardGreenStarGsersTrendDao>();
            List<MainDashboardGreenStarServiceComparisonDao> greenStarServiceComparisonRows = isGreenStar
                ? GetGreenStarServiceComparisonRows(programId, fromDate, toDate)
                : new List<MainDashboardGreenStarServiceComparisonDao>();
            List<MainDashboardDropoutComparisonDao> greenStarDropoutComparisonRows = isGreenStar
                ? GetGreenStarDropoutComparisonRows(programId, fromDate, toDate)
                : new List<MainDashboardDropoutComparisonDao>();
            List<MainDashboardVisitedNonVisitedDao> greenStarOutletCoverageRows = isGreenStar
                ? GetGreenStarOutletCoverageRows(programId, fromDate, toDate)
                : new List<MainDashboardVisitedNonVisitedDao>();
            List<MainDashboardMonthYearCompareDao> greenStarSalesVolumeRows = isGreenStar
                ? GetGreenStarSalesVolumeRows(fromDate, toDate, null)
                : new List<MainDashboardMonthYearCompareDao>();
            List<MainDashboardLabelValueDao> greenStarSignboardStatusRows = isGreenStar
                ? GetGreenStarSignboardStatusRows(programId, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> pinkStarProviderStatusRows = isPinkStar
                ? GetPinkStarProviderStatusRows(programId, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardTargetAchievementDao> pinkStarTrainingStatusRows = isPinkStar
                ? GetPinkStarTrainingStatusRows(programId, fromDate, toDate, null)
                : new List<MainDashboardTargetAchievementDao>();
            List<MainDashboardTrainingAreaOfficeDao> pinkStarTrainedAreaRows = isPinkStar
                ? GetPinkStarTrainedAreaRows(programId, fromDate, toDate)
                : new List<MainDashboardTrainingAreaOfficeDao>();
            List<MainDashboardVisitedNonVisitedDao> pinkStarEffectiveVisitRows = isPinkStar
                ? GetPinkStarEffectiveVisitRows(programId, fromDate, toDate)
                : new List<MainDashboardVisitedNonVisitedDao>();
            List<MainDashboardVisitedNonVisitedDao> pinkStarPoFoVisitRows = isPinkStar
                ? GetPinkStarPoFoVisitRows(programId, fromDate, toDate)
                : new List<MainDashboardVisitedNonVisitedDao>();
            List<MainDashboardTargetAchievementDao> pinkStarFcVisitRows = isPinkStar
                ? GetPinkStarFcVisitRows(fromDate, toDate)
                : new List<MainDashboardTargetAchievementDao>();
            List<MainDashboardMonthYearCompareDao> pinkStarSalesRevenueRows = isPinkStar
                ? GetSalesRevenueRows("sp_GET_PinkStarSalesRevenueLastYearVsCurrentYear_Dashboard", fromDate, toDate, null)
                : new List<MainDashboardMonthYearCompareDao>();
            List<MainDashboardTargetAchievementDao> pinkStarSalesIudRows = isPinkStar
                ? GetPinkStarIudSalesTargetAchievementRows(bspAreaOfficeId, fromDate, toDate)
                : new List<MainDashboardTargetAchievementDao>();
            List<MainDashboardTargetAchievementDao> pinkStarSalesImplantRows = isPinkStar
                ? GetPinkStarImplantSalesTargetAchievementRows(bspAreaOfficeId, fromDate, toDate)
                : new List<MainDashboardTargetAchievementDao>();
            List<MainDashboardLabelValueDao> pinkStarActiveAreaRows = isPinkStar
                ? GetActiveProvidersByAreaOfficeRows("sp_GET_PinkStarActiveProvidersByAreaOffice_Dashboard")
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> pinkStarActiveRegionRows = isPinkStar
                ? GetPinkStarActiveRegionRows(programId, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardTrainingAreaOfficeDao> roseStarTrainedAreaRows = isRoseStar
                ? GetRoseStarTrainedAreaRows(programId, fromDate, toDate)
                : new List<MainDashboardTrainingAreaOfficeDao>();
            List<MainDashboardTargetAchievementDao> roseStarBasicTrainingRows = isRoseStar
                ? GetRoseStarBasicTrainingStatusRows(programId, fromDate, toDate)
                : new List<MainDashboardTargetAchievementDao>();
            List<MainDashboardTargetAchievementDao> roseStarRefresherTrainingRows = isRoseStar
                ? GetRoseStarRefresherTrainingStatusRows(programId, fromDate, toDate)
                : new List<MainDashboardTargetAchievementDao>();
            List<MainDashboardLabelValueDao> roseStarActiveAreaRows = isRoseStar
                ? GetRoseStarActiveAreaRows(programId, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> roseStarActiveDistrictRows = isRoseStar
                ? GetRoseStarActiveDistrictRows(programId, null, fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardMonthYearCompareDao> roseStarSalesRevenueRows = isRoseStar
                ? GetSalesRevenueRows("sp_GET_RoseStarSalesRevenueLastYearVsCurrentYear_Dashboard", fromDate, toDate, null)
                : new List<MainDashboardMonthYearCompareDao>();
            List<MainDashboardTargetAchievementDao> roseStarVisitRows = isRoseStar
                ? GetRoseStarVisitRows(programId, fromDate, toDate)
                : new List<MainDashboardTargetAchievementDao>();
            List<MainDashboardVisitedNonVisitedDao> roseStarPoFoVisitRows = isRoseStar
                ? GetRoseStarPoFoVisitRows(programId, fromDate, toDate)
                : new List<MainDashboardVisitedNonVisitedDao>();
            List<MainDashboardGmpMonthlySummaryDao> roseStarGmpMonthlyRows = isRoseStar
                ? GetRoseStarGmpMonthlyRows(fromDate, toDate)
                : new List<MainDashboardGmpMonthlySummaryDao>();
            List<MainDashboardLabelValueDao> clinicPharmacyClinicClientRows = isClinicPharmacy
                ? GetClinicPharmacyClinicClientRows(fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> clinicPharmacyClinicRevenueRows = isClinicPharmacy
                ? GetClinicPharmacyClinicRevenueRows(fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardMonthClinicClientDao> clinicPharmacyMonthlyClientRows = isClinicPharmacy
                ? GetClinicPharmacyMonthlyClientRows(fromDate, toDate)
                : new List<MainDashboardMonthClinicClientDao>();
            List<MainDashboardMonthClinicRevenueDao> clinicPharmacyMonthlyRevenueRows = isClinicPharmacy
                ? GetClinicPharmacyMonthlyRevenueRows(fromDate, toDate)
                : new List<MainDashboardMonthClinicRevenueDao>();
            List<MainDashboardMonthPurchaseSalesDao> clinicPharmacyPurchaseSalesRows = isClinicPharmacy
                ? GetClinicPharmacyPurchaseSalesRows(fromDate, toDate)
                : new List<MainDashboardMonthPurchaseSalesDao>();
            List<MainDashboardMonthSalesMarginDao> clinicPharmacySalesMarginRows = isClinicPharmacy
                ? GetClinicPharmacySalesMarginRows(fromDate, toDate)
                : new List<MainDashboardMonthSalesMarginDao>();
            List<MainDashboardLabelValueDao> clinicPharmacySmcRevenueCompositionRows = isClinicPharmacy
                ? GetClinicPharmacySmcRevenueCompositionRows(fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> clinicPharmacyNiltaraRevenueCompositionRows = isClinicPharmacy
                ? GetClinicPharmacyNiltaraRevenueCompositionRows(fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> clinicPharmacySmcServiceVolumeRows = isClinicPharmacy
                ? GetClinicPharmacySmcServiceVolumeRows(fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> clinicPharmacyNiltaraServiceVolumeRows = isClinicPharmacy
                ? GetClinicPharmacyNiltaraServiceVolumeRows(fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardLabelValueDao> clinicPharmacyRevenueShareRows = isClinicPharmacy
                ? GetClinicPharmacyRevenueShareRows(fromDate, toDate)
                : new List<MainDashboardLabelValueDao>();
            List<MainDashboardChartRowDao> clinicPharmacyIncomeToCostRows = isClinicPharmacy
                ? GetClinicPharmacyIncomeToCostRows()
                : new List<MainDashboardChartRowDao>();
            List<MainDashboardStockRiskRowDao> clinicPharmacyStockRiskRows = isClinicPharmacy
                ? GetClinicPharmacyStockRiskRows(fromDate, toDate)
                : new List<MainDashboardStockRiskRowDao>();
            MainDashboardClinicSummaryDao clinicPharmacyDarussalamSummary = isClinicPharmacy
                ? GetClinicPharmacyClinicSummaryByProcedure("sp_GET_SMCDiagnosticandConsultationCentreDarussalam_Dashboard", "SMC Diagnostic and Consultation Centre, Darussalam", fromDate, toDate)
                : new MainDashboardClinicSummaryDao();
            MainDashboardClinicSummaryDao clinicPharmacyMohammadpurSummary = isClinicPharmacy
                ? GetClinicPharmacyClinicSummaryByProcedure("sp_GET_SMCDiagnosticandConsultationCentreMohammadpur_Dashboard", "SMC Diagnostic and Consultation Centre, Mohammadpur", fromDate, toDate)
                : new MainDashboardClinicSummaryDao();
            MainDashboardClinicSummaryDao clinicPharmacyNiltaraSummary = isClinicPharmacy
                ? GetClinicPharmacyClinicSummary("SMC Niltara Clinic", fromDate, toDate)
                : new MainDashboardClinicSummaryDao();

            return new MainDashboardDataDao
            {
                Summary = new MainDashboardSummaryDao
                {
                    Title = "Main Dashboard",
                    Subtitle = "Program-wise KPI summary by tab and date range",
                    TotalCards = 2,
                    TotalCharts = 0,
                    TotalTables = 0,
                    ProgramId = programId,
                    ProgramName = selectedProgramName,
                    ActiveProviderCount = activeProviderCount,
                    CurrentActiveProviderCount = currentActiveProviderCount,
                    NewEnrollCount = newEnrollCount,
                    TotalVisits = visitStats.TotalVisits,
                    UniqueVisited = visitStats.UniqueVisited,
                    MultipleVisitProviders = visitStats.MultipleVisitProviders,
                    TotalDropoutProviders = dropoutCount,
                    ClinicPharmacyTotalClients = clinicPharmacyTotalClients,
                    ClinicPharmacyTotalRevenue = clinicPharmacyTotalRevenue,
                    ClinicPharmacyProductPurchase = clinicPharmacyProductPurchase,
                    ClinicPharmacySalesProceeds = clinicPharmacySalesProceeds,
                    ClinicPharmacySalesMargin = clinicPharmacySalesMargin,
                    ClinicPharmacyCashInHand = clinicPharmacyCashInHand,
                    ClinicPharmacyOutOfStockItems = clinicPharmacyOutOfStockItems
                },
                ProgramTabs = tabs,
                BlueStarAreaDistrictRows = blueStarAreaDistrictRows,
                DropoutAreaRows = dropoutAreaRows,
                BasicTrainingAreaRows = basicTrainingAreaRows,
                RefresherTrainingAreaRows = refresherTrainingAreaRows,
                BlueStarSalesRows = blueStarSalesRows,
                BlueStarSalesRevenueRows = blueStarSalesRevenueRows,
                BlueStarMonthlyServiceTrendRows = blueStarMonthlyServiceTrendRows,
                BlueStarActiveAreaRows = blueStarActiveAreaRows,
                GreenStarActiveAreaRows = greenStarActiveAreaRows,
                GreenStarProviderGrowthRows = greenStarProviderGrowthRows,
                GreenStarBasicTrainingCompletionRows = greenStarBasicTrainingCompletionRows,
                GreenStarRefresherTrainingCompletionRows = greenStarRefresherTrainingCompletionRows,
                GreenStarGsersTrendRows = greenStarGsersTrendRows,
                GreenStarServiceComparisonRows = greenStarServiceComparisonRows,
                GreenStarDropoutComparisonRows = greenStarDropoutComparisonRows,
                GreenStarOutletCoverageRows = greenStarOutletCoverageRows,
                GreenStarSalesVolumeRows = greenStarSalesVolumeRows,
                GreenStarSignboardStatusRows = greenStarSignboardStatusRows,
                PinkStarProviderStatusRows = pinkStarProviderStatusRows,
                PinkStarTrainingStatusRows = pinkStarTrainingStatusRows,
                PinkStarTrainedAreaRows = pinkStarTrainedAreaRows,
                PinkStarEffectiveVisitRows = pinkStarEffectiveVisitRows,
                PinkStarPoFoVisitRows = pinkStarPoFoVisitRows,
                PinkStarFcVisitRows = pinkStarFcVisitRows,
                PinkStarSalesRevenueRows = pinkStarSalesRevenueRows,
                PinkStarSalesIudRows = pinkStarSalesIudRows,
                PinkStarSalesImplantRows = pinkStarSalesImplantRows,
                PinkStarActiveAreaRows = pinkStarActiveAreaRows,
                PinkStarActiveRegionRows = pinkStarActiveRegionRows,
                RoseStarTrainedAreaRows = roseStarTrainedAreaRows,
                RoseStarBasicTrainingRows = roseStarBasicTrainingRows,
                RoseStarRefresherTrainingRows = roseStarRefresherTrainingRows,
                RoseStarActiveAreaRows = roseStarActiveAreaRows,
                RoseStarActiveDistrictRows = roseStarActiveDistrictRows,
                RoseStarSalesRevenueRows = roseStarSalesRevenueRows,
                RoseStarVisitRows = roseStarVisitRows,
                RoseStarPoFoVisitRows = roseStarPoFoVisitRows,
                RoseStarGmpMonthlyRows = roseStarGmpMonthlyRows,
                ClinicPharmacyClinicClientRows = clinicPharmacyClinicClientRows,
                ClinicPharmacyClinicRevenueRows = clinicPharmacyClinicRevenueRows,
                ClinicPharmacyMonthlyClientRows = clinicPharmacyMonthlyClientRows,
                ClinicPharmacyMonthlyRevenueRows = clinicPharmacyMonthlyRevenueRows,
                ClinicPharmacyPurchaseSalesRows = clinicPharmacyPurchaseSalesRows,
                ClinicPharmacySalesMarginRows = clinicPharmacySalesMarginRows,
                ClinicPharmacySmcRevenueCompositionRows = clinicPharmacySmcRevenueCompositionRows,
                ClinicPharmacyNiltaraRevenueCompositionRows = clinicPharmacyNiltaraRevenueCompositionRows,
                ClinicPharmacySmcServiceVolumeRows = clinicPharmacySmcServiceVolumeRows,
                ClinicPharmacyNiltaraServiceVolumeRows = clinicPharmacyNiltaraServiceVolumeRows,
                ClinicPharmacyRevenueShareRows = clinicPharmacyRevenueShareRows,
                ClinicPharmacyIncomeToCostRows = clinicPharmacyIncomeToCostRows,
                ClinicPharmacyStockRiskRows = clinicPharmacyStockRiskRows,
                ClinicPharmacyDarussalamSummary = clinicPharmacyDarussalamSummary,
                ClinicPharmacyMohammadpurSummary = clinicPharmacyMohammadpurSummary,
                ClinicPharmacyNiltaraSummary = clinicPharmacyNiltaraSummary,
                ChartRows = new List<MainDashboardChartRowDao>(),
                TableRows = new List<MainDashboardTableRowDao>()
            };
        }

        private static bool IsBlueStarProgram(string? programName)
        {
            return !string.IsNullOrWhiteSpace(programName)
                && programName.IndexOf("blue star", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsGreenStarProgram(string? programName)
        {
            return !string.IsNullOrWhiteSpace(programName)
                && programName.IndexOf("green star", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsPinkStarProgram(string? programName)
        {
            return !string.IsNullOrWhiteSpace(programName)
                && programName.IndexOf("pink star", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsRoseStarProgram(string? programName)
        {
            return !string.IsNullOrWhiteSpace(programName)
                && programName.IndexOf("rose star", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsClinicPharmacyProgram(string? programName)
        {
            if (string.IsNullOrWhiteSpace(programName))
            {
                return false;
            }

            string normalized = programName.Replace(" ", string.Empty);
            return normalized.IndexOf("clinicandpharmacy", StringComparison.OrdinalIgnoreCase) >= 0
                || normalized.IndexOf("clinicpharmacy", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private List<MainDashboardLabelValueDao> GetClinicPharmacyClinicClientRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicWiseTotalClients_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("ClinicName")
                            ? Convert.ToString(row["ClinicName"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("TotalClients") && row["TotalClients"] != DBNull.Value
                            ? Convert.ToInt32(row["TotalClients"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private int GetClinicPharmacyTotalClients(DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacyTotalClients_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0;
                }

                DataRow row = dt.Rows[0];
                return row.Table.Columns.Contains("TotalClients") && row["TotalClients"] != DBNull.Value
                    ? Convert.ToInt32(row["TotalClients"])
                    : 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0;
            }
        }

        private decimal GetClinicPharmacyTotalRevenue(DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacyTotalRevenue_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0m;
                }

                DataRow row = dt.Rows[0];
                return row.Table.Columns.Contains("TotalRevenue") && row["TotalRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["TotalRevenue"])
                    : 0m;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0m;
            }
        }

        private decimal GetClinicPharmacyProductPurchase(DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacyProductPurchase_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0m;
                }

                DataRow row = dt.Rows[0];
                return row.Table.Columns.Contains("ProductPurchase") && row["ProductPurchase"] != DBNull.Value
                    ? Convert.ToDecimal(row["ProductPurchase"])
                    : 0m;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0m;
            }
        }

        private decimal GetClinicPharmacySalesProceeds(DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacySalesProceeds_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0m;
                }

                DataRow row = dt.Rows[0];
                return row.Table.Columns.Contains("SalesProceeds") && row["SalesProceeds"] != DBNull.Value
                    ? Convert.ToDecimal(row["SalesProceeds"])
                    : 0m;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0m;
            }
        }

        private int GetClinicPharmacyOutOfStockItems(DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacyOutOfStockItems_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0;
                }

                DataRow row = dt.Rows[0];
                return row.Table.Columns.Contains("OutOfStockItems") && row["OutOfStockItems"] != DBNull.Value
                    ? Convert.ToInt32(row["OutOfStockItems"])
                    : 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0;
            }
        }

        private List<MainDashboardStockRiskRowDao> GetClinicPharmacyStockRiskRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardStockRiskRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacyStockRiskTable_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardStockRiskRowDao
                    {
                        Product = row.Table.Columns.Contains("Product")
                            ? Convert.ToString(row["Product"]) ?? string.Empty
                            : string.Empty,
                        Category = row.Table.Columns.Contains("Category")
                            ? Convert.ToString(row["Category"]) ?? string.Empty
                            : string.Empty,
                        CurrentStock = row.Table.Columns.Contains("CurrentStock") && row["CurrentStock"] != DBNull.Value
                            ? Convert.ToDecimal(row["CurrentStock"])
                            : 0m,
                        Status = row.Table.Columns.Contains("Status")
                            ? Convert.ToString(row["Status"]) ?? string.Empty
                            : string.Empty
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardChartRowDao> GetClinicPharmacyIncomeToCostRows()
        {
            var list = new List<MainDashboardChartRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicWiseIncomeToCost_Dashboard");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardChartRowDao
                    {
                        Label = row.Table.Columns.Contains("ClinicName")
                            ? Convert.ToString(row["ClinicName"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("IncomeToCostPercent") && row["IncomeToCostPercent"] != DBNull.Value
                            ? Convert.ToDecimal(row["IncomeToCostPercent"])
                            : 0m
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private decimal GetClinicPharmacySalesMargin(DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacySalesMargin_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0m;
                }

                DataRow row = dt.Rows[0];
                return row.Table.Columns.Contains("SalesMargin") && row["SalesMargin"] != DBNull.Value
                    ? Convert.ToDecimal(row["SalesMargin"])
                    : 0m;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0m;
            }
        }

        private decimal GetClinicPharmacyCashInHand(DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacyCashInHand_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0m;
                }

                DataRow row = dt.Rows[0];
                return row.Table.Columns.Contains("CashInHand") && row["CashInHand"] != DBNull.Value
                    ? Convert.ToDecimal(row["CashInHand"])
                    : 0m;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0m;
            }
        }

        private MainDashboardClinicSummaryDao GetClinicPharmacyClinicSummary(string clinicName, DateTime? fromDate, DateTime? toDate)
        {
            var item = new MainDashboardClinicSummaryDao
            {
                ClinicName = clinicName
            };
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(
                    "sp_GET_ClinicPharmacyClinicSummary_Dashboard",
                    new List<SqlParameter>
                    {
                        new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                        new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                    });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return item;
                }

                DataRow row = dt.Rows[0];
                item.TotalClients = row.Table.Columns.Contains("TotalClients") && row["TotalClients"] != DBNull.Value
                    ? Convert.ToInt32(row["TotalClients"])
                    : (row.Table.Columns.Contains("TotalClientFlow") && row["TotalClientFlow"] != DBNull.Value
                        ? Convert.ToInt32(row["TotalClientFlow"])
                        : 0);
                item.TotalRevenue = row.Table.Columns.Contains("TotalRevenue") && row["TotalRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["TotalRevenue"])
                    : 0m;
                item.NewClients = row.Table.Columns.Contains("NewClients") && row["NewClients"] != DBNull.Value
                    ? Convert.ToInt32(row["NewClients"])
                    : 0;
                item.LabRevenue = row.Table.Columns.Contains("LabRevenue") && row["LabRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["LabRevenue"])
                    : (row.Table.Columns.Contains("PathologicalTest") && row["PathologicalTest"] != DBNull.Value
                        ? Convert.ToDecimal(row["PathologicalTest"])
                        : 0m);
                item.AppointmentRevenue = row.Table.Columns.Contains("AppointmentRevenue") && row["AppointmentRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["AppointmentRevenue"])
                    : ((row.Table.Columns.Contains("RoutineConsultation") && row["RoutineConsultation"] != DBNull.Value
                            ? Convert.ToDecimal(row["RoutineConsultation"])
                            : 0m)
                        + (row.Table.Columns.Contains("SpecialistConsultation") && row["SpecialistConsultation"] != DBNull.Value
                            ? Convert.ToDecimal(row["SpecialistConsultation"])
                            : 0m));
                item.ClientGrowth = row.Table.Columns.Contains("ClientGrowth") && row["ClientGrowth"] != DBNull.Value
                    ? Convert.ToDecimal(row["ClientGrowth"])
                    : 0m;
                item.RoutineConsultation = row.Table.Columns.Contains("RoutineConsultation") && row["RoutineConsultation"] != DBNull.Value
                    ? Convert.ToDecimal(row["RoutineConsultation"])
                    : 0m;
                item.SpecialistConsultation = row.Table.Columns.Contains("SpecialistConsultation") && row["SpecialistConsultation"] != DBNull.Value
                    ? Convert.ToDecimal(row["SpecialistConsultation"])
                    : 0m;
                item.PathologicalTest = row.Table.Columns.Contains("PathologicalTest") && row["PathologicalTest"] != DBNull.Value
                    ? Convert.ToDecimal(row["PathologicalTest"])
                    : 0m;
                item.TotalClientFlow = row.Table.Columns.Contains("TotalClientFlow") && row["TotalClientFlow"] != DBNull.Value
                    ? Convert.ToInt32(row["TotalClientFlow"])
                    : 0;

                return item;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return item;
            }
        }

        private MainDashboardClinicSummaryDao GetClinicPharmacyClinicSummaryByProcedure(string procedureName, string clinicName, DateTime? fromDate, DateTime? toDate)
        {
            var item = new MainDashboardClinicSummaryDao
            {
                ClinicName = clinicName
            };
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(
                    procedureName,
                    new List<SqlParameter>
                    {
                        new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                        new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                    });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return item;
                }

                DataRow row = dt.Rows[0];
                item.TotalClients = row.Table.Columns.Contains("TotalClients") && row["TotalClients"] != DBNull.Value
                    ? Convert.ToInt32(row["TotalClients"])
                    : 0;
                item.TotalRevenue = row.Table.Columns.Contains("TotalRevenue") && row["TotalRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["TotalRevenue"])
                    : 0m;
                item.NewClients = row.Table.Columns.Contains("NewClients") && row["NewClients"] != DBNull.Value
                    ? Convert.ToInt32(row["NewClients"])
                    : 0;
                item.LabRevenue = row.Table.Columns.Contains("LabRevenue") && row["LabRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["LabRevenue"])
                    : 0m;
                item.AppointmentRevenue = row.Table.Columns.Contains("AppointmentRevenue") && row["AppointmentRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["AppointmentRevenue"])
                    : 0m;
                item.ClientGrowth = row.Table.Columns.Contains("ClientGrowth") && row["ClientGrowth"] != DBNull.Value
                    ? Convert.ToDecimal(row["ClientGrowth"])
                    : 0m;

                return item;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return item;
            }
        }

        private MainDashboardClinicSummaryDao GetClinicPharmacyClinicSummaryByProcedure(string procedureName, string clinicName)
        {
            var item = new MainDashboardClinicSummaryDao
            {
                ClinicName = clinicName
            };
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(procedureName);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return item;
                }

                DataRow row = dt.Rows[0];
                item.TotalClients = row.Table.Columns.Contains("TotalClients") && row["TotalClients"] != DBNull.Value
                    ? Convert.ToInt32(row["TotalClients"])
                    : 0;
                item.TotalRevenue = row.Table.Columns.Contains("TotalRevenue") && row["TotalRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["TotalRevenue"])
                    : 0m;
                item.NewClients = row.Table.Columns.Contains("NewClients") && row["NewClients"] != DBNull.Value
                    ? Convert.ToInt32(row["NewClients"])
                    : 0;
                item.LabRevenue = row.Table.Columns.Contains("LabRevenue") && row["LabRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["LabRevenue"])
                    : 0m;
                item.AppointmentRevenue = row.Table.Columns.Contains("AppointmentRevenue") && row["AppointmentRevenue"] != DBNull.Value
                    ? Convert.ToDecimal(row["AppointmentRevenue"])
                    : 0m;
                item.ClientGrowth = row.Table.Columns.Contains("ClientGrowth") && row["ClientGrowth"] != DBNull.Value
                    ? Convert.ToDecimal(row["ClientGrowth"])
                    : 0m;
                item.RoutineConsultation = row.Table.Columns.Contains("RoutineConsultation") && row["RoutineConsultation"] != DBNull.Value
                    ? Convert.ToDecimal(row["RoutineConsultation"])
                    : 0m;
                item.SpecialistConsultation = row.Table.Columns.Contains("SpecialistConsultation") && row["SpecialistConsultation"] != DBNull.Value
                    ? Convert.ToDecimal(row["SpecialistConsultation"])
                    : 0m;
                item.PathologicalTest = row.Table.Columns.Contains("PathologicalTest") && row["PathologicalTest"] != DBNull.Value
                    ? Convert.ToDecimal(row["PathologicalTest"])
                    : 0m;
                item.TotalClientFlow = row.Table.Columns.Contains("TotalClientFlow") && row["TotalClientFlow"] != DBNull.Value
                    ? Convert.ToInt32(row["TotalClientFlow"])
                    : 0;

                return item;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return item;
            }
        }

        public List<MainDashboardSalesRowDao> GetBlueStarSalesRowsForFilter(
            DateTime? fromDate,
            DateTime? toDate,
            int? areaOfficeId,
            string? programOfficerId,
            string? productCode)
        {
            return GetBlueStarSalesRows(fromDate, toDate, areaOfficeId, programOfficerId, productCode);
        }

        private List<MainDashboardSalesRowDao> GetBlueStarSalesRows(
            DateTime? fromDate,
            DateTime? toDate,
            int? areaOfficeId = null,
            string? programOfficerId = null,
            string? productCode = null)
        {
            var list = new List<MainDashboardSalesRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_BlueStarAreaOfficeProductSales_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@ProgramOfficerID", string.IsNullOrWhiteSpace(programOfficerId) ? DBNull.Value : programOfficerId.Trim()),
                    new SqlParameter("@ProductCode", string.IsNullOrWhiteSpace(productCode) ? DBNull.Value : productCode.Trim())
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardSalesRowDao
                    {
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") && row["AreaOfficeId"] != DBNull.Value
                            ? Convert.ToInt32(row["AreaOfficeId"])
                            : 0,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : row.Table.Columns.Contains("Office")
                                ? Convert.ToString(row["Office"]) ?? string.Empty
                            : string.Empty,
                        OfficeCode = row.Table.Columns.Contains("OfficeCode")
                            ? Convert.ToString(row["OfficeCode"]) ?? string.Empty
                            : string.Empty,
                        ProgramOfficerId = row.Table.Columns.Contains("ProgramOfficerID")
                            ? Convert.ToString(row["ProgramOfficerID"]) ?? string.Empty
                            : string.Empty,
                        ProgramOfficer = row.Table.Columns.Contains("ProgramOfficer")
                            ? Convert.ToString(row["ProgramOfficer"]) ?? string.Empty
                            : string.Empty,
                        ProductCode = row.Table.Columns.Contains("ProductCode")
                            ? Convert.ToString(row["ProductCode"]) ?? string.Empty
                            : string.Empty,
                        Product = row.Table.Columns.Contains("Product")
                            ? Convert.ToString(row["Product"]) ?? string.Empty
                            : string.Empty,
                        Qty = row.Table.Columns.Contains("Qty") && row["Qty"] != DBNull.Value
                            ? Convert.ToDecimal(row["Qty"])
                            : 0m,
                        Amount = row.Table.Columns.Contains("Amount") && row["Amount"] != DBNull.Value
                            ? Convert.ToDecimal(row["Amount"])
                            : 0m,
                        Uom = row.Table.Columns.Contains("UOM")
                            ? Convert.ToString(row["UOM"]) ?? string.Empty
                            : string.Empty
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardBlueStarMonthlyServiceTrendDao> GetBlueStarMonthlyServiceTrendRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardBlueStarMonthlyServiceTrendDao>();
            DataTable? dt = null;
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
            };
            var db = new DataAccessManager();

            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                dt = db.GetDataTable("sp_GET_BlueStarMonthlyServicePerformanceTrend_Dashboard", parameters);
                db.SqlConnectionClose();
                return MapBlueStarMonthlyServiceTrendRows(dt);
            }
            catch
            {
                db.SqlConnectionClose(true);

                try
                {
                    db = new DataAccessManager();
                    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                    dt = db.GetDataTableByQuery(@"
                        ;WITH SourceRows AS
                        (
                            SELECT
                                  ServiceName = LTRIM(RTRIM(ISNULL(msp.ServiceName, '')))
                                , MonthStart = DATEFROMPARTS(YEAR(msp.[Date]), MONTH(msp.[Date]), 1)
                                , QuantityValue = TRY_CONVERT(DECIMAL(18, 2), REPLACE(NULLIF(LTRIM(RTRIM(ISNULL(msp.Quantity, ''))), ''), ',', ''))
                            FROM dbo.tbl_MonthlyServicePerformanceTrend msp WITH (NOLOCK)
                            LEFT JOIN dbo.tbl_PM_Program p WITH (NOLOCK)
                                ON LTRIM(RTRIM(ISNULL(p.ProgramCode, ''))) = LTRIM(RTRIM(ISNULL(msp.ProgramCode, '')))
                            WHERE msp.[Date] IS NOT NULL
                              AND LTRIM(RTRIM(ISNULL(msp.ServiceName, ''))) <> ''
                              AND (@ProgramId IS NULL OR p.ProgramId = @ProgramId)
                              AND (@FromDate IS NULL OR CAST(msp.[Date] AS DATE) >= @FromDate)
                              AND (@ToDate IS NULL OR CAST(msp.[Date] AS DATE) <= @ToDate)
                        )
                        SELECT
                              ServiceName
                            , MonthStart
                            , MonthLabel = LEFT(DATENAME(MONTH, MonthStart), 3) + '''' + RIGHT(CONVERT(VARCHAR(4), YEAR(MonthStart)), 2)
                            , ServiceCount = SUM(ISNULL(QuantityValue, 0))
                        FROM SourceRows
                        GROUP BY
                              ServiceName
                            , MonthStart
                        ORDER BY
                              MonthStart
                            , ServiceName;", parameters);
                    db.SqlConnectionClose();

                    return MapBlueStarMonthlyServiceTrendRows(dt);
                }
                catch
                {
                    db.SqlConnectionClose(true);
                    return list;
                }
            }
        }

        private static List<MainDashboardBlueStarMonthlyServiceTrendDao> MapBlueStarMonthlyServiceTrendRows(DataTable? dt)
        {
            var list = new List<MainDashboardBlueStarMonthlyServiceTrendDao>();

            if (dt == null || dt.Rows.Count == 0)
            {
                return list;
            }

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new MainDashboardBlueStarMonthlyServiceTrendDao
                {
                    ServiceName = row.Table.Columns.Contains("ServiceName")
                        ? Convert.ToString(row["ServiceName"]) ?? string.Empty
                        : string.Empty,
                    MonthStart = row.Table.Columns.Contains("MonthStart") && row["MonthStart"] != DBNull.Value
                        ? Convert.ToDateTime(row["MonthStart"])
                        : null,
                    MonthLabel = row.Table.Columns.Contains("MonthLabel")
                        ? Convert.ToString(row["MonthLabel"]) ?? string.Empty
                        : string.Empty,
                    ServiceCount = row.Table.Columns.Contains("ServiceCount") && row["ServiceCount"] != DBNull.Value
                        ? Convert.ToDecimal(row["ServiceCount"])
                        : 0m
                });
            }

            return list;
        }

        private List<MainDashboardLabelValueDao> GetClinicPharmacyClinicRevenueRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicWiseTotalRevenue_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("ClinicName")
                            ? Convert.ToString(row["ClinicName"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("TotalRevenue") && row["TotalRevenue"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["TotalRevenue"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardMonthClinicClientDao> GetClinicPharmacyMonthlyClientRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardMonthClinicClientDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_MonthWiseClientFlowByClinic_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardMonthClinicClientDao
                    {
                        MonthYear = row.Table.Columns.Contains("MonthYear")
                            ? Convert.ToString(row["MonthYear"]) ?? string.Empty
                            : string.Empty,
                        SmcClinic = row.Table.Columns.Contains("SMC_Clinic") && row["SMC_Clinic"] != DBNull.Value
                            ? Convert.ToInt32(row["SMC_Clinic"])
                            : 0,
                        SmcNiltara = row.Table.Columns.Contains("SMC_Niltara") && row["SMC_Niltara"] != DBNull.Value
                            ? Convert.ToInt32(row["SMC_Niltara"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardMonthClinicRevenueDao> GetClinicPharmacyMonthlyRevenueRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardMonthClinicRevenueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_MonthWiseRevenueByClinic_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardMonthClinicRevenueDao
                    {
                        MonthYear = row.Table.Columns.Contains("MonthYear")
                            ? Convert.ToString(row["MonthYear"]) ?? string.Empty
                            : string.Empty,
                        SmcClinicRevenue = row.Table.Columns.Contains("SMC_Clinic_Revenue") && row["SMC_Clinic_Revenue"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["SMC_Clinic_Revenue"])))
                            : 0,
                        SmcNiltaraRevenue = row.Table.Columns.Contains("SMC_Niltara_Revenue") && row["SMC_Niltara_Revenue"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["SMC_Niltara_Revenue"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardMonthPurchaseSalesDao> GetClinicPharmacyPurchaseSalesRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardMonthPurchaseSalesDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PharmacyPurchaseVsSales_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardMonthPurchaseSalesDao
                    {
                        MonthYear = row.Table.Columns.Contains("MonthYear")
                            ? Convert.ToString(row["MonthYear"]) ?? string.Empty
                            : string.Empty,
                        ProductPurchase = row.Table.Columns.Contains("ProductPurchase") && row["ProductPurchase"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["ProductPurchase"])))
                            : 0,
                        SalesProceeds = row.Table.Columns.Contains("SalesProceeds") && row["SalesProceeds"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["SalesProceeds"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardMonthSalesMarginDao> GetClinicPharmacySalesMarginRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardMonthSalesMarginDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PharmacySalesMargin_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardMonthSalesMarginDao
                    {
                        MonthYear = row.Table.Columns.Contains("MonthYear")
                            ? Convert.ToString(row["MonthYear"]) ?? string.Empty
                            : string.Empty,
                        SalesMargin = row.Table.Columns.Contains("SalesMargin") && row["SalesMargin"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["SalesMargin"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetClinicPharmacySmcRevenueCompositionRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_SMCClinicRevenueComposition_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Type")
                            ? Convert.ToString(row["Type"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("Revenue") && row["Revenue"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["Revenue"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetClinicPharmacyNiltaraRevenueCompositionRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_SMCNiltaraRevenueComposition_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Type")
                            ? Convert.ToString(row["Type"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("Revenue") && row["Revenue"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["Revenue"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetClinicPharmacySmcServiceVolumeRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_SMCClinicServiceVolume_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Type")
                            ? Convert.ToString(row["Type"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("ServiceVolume") && row["ServiceVolume"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["ServiceVolume"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetClinicPharmacyNiltaraServiceVolumeRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_SMCNiltaraServiceVolume_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Type")
                            ? Convert.ToString(row["Type"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("ServiceVolume") && row["ServiceVolume"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["ServiceVolume"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetClinicPharmacyRevenueShareRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_ClinicPharmacyRevenueShare_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Type")
                            ? Convert.ToString(row["Type"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("Revenue") && row["Revenue"] != DBNull.Value
                            ? Convert.ToInt32(Math.Round(Convert.ToDecimal(row["Revenue"])))
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetRoseStarActiveAreaRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            return GetActiveProvidersByAreaOfficeRows("sp_GET_RoseStarActiveProvidersByAreaOffice_Dashboard");
        }

        private List<MainDashboardLabelValueDao> GetActiveProvidersByAreaOfficeRows(string procedureName)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(procedureName);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("ActiveProviderCount") && row["ActiveProviderCount"] != DBNull.Value
                            ? Convert.ToInt32(row["ActiveProviderCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        public List<MainDashboardMonthYearCompareDao> GetGreenStarSalesVolumeRowsForFilter(DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            return GetGreenStarSalesVolumeRows(fromDate, toDate, areaOfficeId);
        }

        private List<MainDashboardMonthYearCompareDao> GetGreenStarSalesVolumeRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            return GetSalesRevenueRows("sp_GET_GSPSalesVolumeLastYearVsCurrentYear_Dashboard", fromDate, toDate, areaOfficeId);
        }

        public List<MainDashboardMonthYearCompareDao> GetSalesRevenueRowsForFilter(string starType, DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            string procedureName = (starType ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "blue" => "sp_GET_BlueStarSalesRevenueLastYearVsCurrentYear_Dashboard",
                "pink" => "sp_GET_PinkStarSalesRevenueLastYearVsCurrentYear_Dashboard",
                "rose" => "sp_GET_RoseStarSalesRevenueLastYearVsCurrentYear_Dashboard",
                "green" => "sp_GET_GSPSalesVolumeLastYearVsCurrentYear_Dashboard",
                _ => string.Empty
            };

            return string.IsNullOrWhiteSpace(procedureName)
                ? new List<MainDashboardMonthYearCompareDao>()
                : GetSalesRevenueRows(procedureName, fromDate, toDate, areaOfficeId);
        }

        private List<MainDashboardMonthYearCompareDao> GetSalesRevenueRows(string procedureName, DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            var list = new List<MainDashboardMonthYearCompareDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(procedureName, new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardMonthYearCompareDao
                    {
                        MonthLabel = row.Table.Columns.Contains("MonthLabel")
                            ? Convert.ToString(row["MonthLabel"]) ?? string.Empty
                            : string.Empty,
                        LastYearValue = row.Table.Columns.Contains("LastYearValue") && row["LastYearValue"] != DBNull.Value
                            ? Convert.ToDecimal(row["LastYearValue"])
                            : 0m,
                        CurrentYearValue = row.Table.Columns.Contains("CurrentYearValue") && row["CurrentYearValue"] != DBNull.Value
                            ? Convert.ToDecimal(row["CurrentYearValue"])
                            : 0m
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTrainingAreaOfficeDao> GetRoseStarTrainedAreaRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTrainingAreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_RoseStarTrainedProvidersByAreaOffice_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTrainingAreaOfficeDao
                    {
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty,
                        TrainingCount = row.Table.Columns.Contains("TrainingCount") && row["TrainingCount"] != DBNull.Value
                            ? Convert.ToInt32(row["TrainingCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetRoseStarTrainingStatusRows(string trainingType, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_RoseStarTrainedProvidersByAreaOffice_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@TrainingType", trainingType),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int achievementCount = GetInt(row, "AchievementCount", "TrainingCount");
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "AreaOfficeName", "Label"),
                        TargetCount = GetInt(row, "TargetCount", "GoalCount"),
                        AchievementCount = achievementCount
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetRoseStarBasicTrainingStatusRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_RSPBasicTrainingStatusTargetAchievement_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "AreaOfficeName", "Label"),
                        TargetCount = GetNullableInt(row, "Target", "TargetCount"),
                        AchievementCount = GetNullableInt(row, "Achievement", "AchievementCount")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetRoseStarRefresherTrainingStatusRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_RSPRefresherTrainingStatusTargetAchievement_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "AreaOfficeName", "Label"),
                        TargetCount = GetNullableInt(row, "Target", "TargetCount"),
                        AchievementCount = GetNullableInt(row, "Achievement", "AchievementCount")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        public List<MainDashboardLabelValueDao> GetRoseStarActiveDistrictRowsForFilter(int? programId, int? divisionId, DateTime? fromDate, DateTime? toDate)
        {
            return GetRoseStarActiveDistrictRows(programId, divisionId, fromDate, toDate);
        }

        private List<MainDashboardLabelValueDao> GetRoseStarActiveDistrictRows(int? programId, int? divisionId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_RoseStarActiveProvidersByDistrict_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("DistrictName")
                            ? Convert.ToString(row["DistrictName"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("ActiveProviderCount") && row["ActiveProviderCount"] != DBNull.Value
                            ? Convert.ToInt32(row["ActiveProviderCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetRoseStarVisitRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_RSPFCWiseSingleMultipleVisit_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int totalProviderCount = GetInt(row, "TotalProviderCount", "TotalRSP", "AllProvider", "TargetCount");
                    int singleVisitCount = GetInt(row, "SingleVisitCount", "AchievementCount");
                    int multipleVisitCount = GetInt(row, "MultipleVisitCount");
                    decimal visitPercentage = GetDecimal(row, "VisitPercentage", "RSPVisitPercentage", "VisitedPercentage");
                    if (visitPercentage <= 0 && totalProviderCount > 0)
                    {
                        visitPercentage = Math.Round(((singleVisitCount + multipleVisitCount) * 100m) / totalProviderCount, 2);
                    }

                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "UserName", "FCName", "Label"),
                        TargetCount = GetInt(row, "TargetCount", "TotalProviderCount", "TotalRSP", "AllProvider"),
                        AchievementCount = GetInt(row, "AchievementCount", "SingleVisitCount"),
                        TotalProviderCount = totalProviderCount,
                        SingleVisitCount = singleVisitCount,
                        MultipleVisitCount = multipleVisitCount,
                        VisitPercentage = visitPercentage
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        public List<MainDashboardVisitedNonVisitedDao> GetRoseStarPoFoVisitRowsForFilter(int? programId, DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            return GetRoseStarPoFoVisitRows(programId, fromDate, toDate, areaOfficeId);
        }

        private List<MainDashboardVisitedNonVisitedDao> GetRoseStarPoFoVisitRows(int? programId, DateTime? fromDate, DateTime? toDate, int? areaOfficeId = null)
        {
            var list = new List<MainDashboardVisitedNonVisitedDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_RSPPOFOWiseSingleMultipleVisit_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int singleVisitCount = GetInt(row, "SingleVisitCount", "VisitedCount");
                    int multipleVisitCount = GetInt(row, "MultipleVisitCount", "NonVisitedCount");
                    list.Add(new MainDashboardVisitedNonVisitedDao
                    {
                        Label = GetString(row, "UserName", "POFOName", "Label"),
                        AreaOfficeName = GetString(row, "AreaOfficeName"),
                        VisitedCount = singleVisitCount,
                        NonVisitedCount = multipleVisitCount,
                        TotalProviderCount = GetInt(row, "TotalProviderCount", "AllProvider"),
                        SingleVisitCount = singleVisitCount,
                        MultipleVisitCount = multipleVisitCount
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardGmpMonthlySummaryDao> GetRoseStarGmpMonthlyRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardGmpMonthlySummaryDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_GMPMonthlySummary_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardGmpMonthlySummaryDao
                    {
                        MonthLabel = GetString(row, "MonthLabel"),
                        TotalGMPServices = GetNullableInt(row, "TotalGMPServices"),
                        TotalMalnourished = GetNullableInt(row, "TotalMalnourished")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }
        private static string GetString(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return Convert.ToString(row[columnName]) ?? string.Empty;
                }
            }

            return string.Empty;
        }

        private static int GetInt(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return Convert.ToInt32(row[columnName]);
                }
            }

            return 0;
        }

        private static int? GetNullableInt(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return Convert.ToInt32(row[columnName]);
                }
            }

            return null;
        }
        private static decimal GetDecimal(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return Convert.ToDecimal(row[columnName]);
                }
            }

            return 0m;
        }

        private List<MainDashboardLabelValueDao> GetPinkStarProviderStatusRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();

            if (programId.GetValueOrDefault() != 31)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PSPProviderStatus_Dashboard");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("ProviderCount") && row["ProviderCount"] != DBNull.Value
                            ? Convert.ToInt32(row["ProviderCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTrainingAreaOfficeDao> GetPinkStarTrainedAreaRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTrainingAreaOfficeDao>();

            if (programId.GetValueOrDefault() != 31)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PSPTrainedProviderByAreaOffice_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                var trainingCountByArea = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string areaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? (Convert.ToString(row["AreaOfficeName"]) ?? string.Empty).Trim()
                            : string.Empty;

                        if (string.IsNullOrWhiteSpace(areaOfficeName))
                        {
                            continue;
                        }

                        int trainingCount = row.Table.Columns.Contains("TrainingCount") && row["TrainingCount"] != DBNull.Value
                            ? Convert.ToInt32(row["TrainingCount"])
                            : 0;

                        trainingCountByArea[areaOfficeName] = trainingCount;
                    }
                }

                var areaOfficeRepo = new AreaOfficeRepository();
                var allAreaOffices = areaOfficeRepo.GetAll();

                foreach (var areaOffice in allAreaOffices)
                {
                    string areaOfficeName = (areaOffice.AreaOfficeName ?? string.Empty).Trim();
                    if (string.IsNullOrWhiteSpace(areaOfficeName))
                    {
                        continue;
                    }

                    list.Add(new MainDashboardTrainingAreaOfficeDao
                    {
                        AreaOfficeName = areaOfficeName,
                        TrainingCount = trainingCountByArea.TryGetValue(areaOfficeName, out int trainingCount)
                            ? trainingCount
                            : 0
                    });
                }

                list.Sort((x, y) =>
                {
                    int countCompare = y.TrainingCount.CompareTo(x.TrainingCount);
                    return countCompare != 0
                        ? countCompare
                        : string.Compare(x.AreaOfficeName, y.AreaOfficeName, StringComparison.OrdinalIgnoreCase);
                });

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        public List<MainDashboardTargetAchievementDao> GetPinkStarTrainingStatusRowsForFilter(DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            return GetPinkStarTrainingStatusRows(31, fromDate, toDate, areaOfficeId);
        }

        private List<MainDashboardTargetAchievementDao> GetPinkStarTrainingStatusRows(int? programId, DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            var list = new List<MainDashboardTargetAchievementDao>();

            if (programId.GetValueOrDefault() != 31)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PSPTrainingStatusTargetAchievement_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        TargetCount = row.Table.Columns.Contains("TargetCount") && row["TargetCount"] != DBNull.Value
                            ? Convert.ToInt32(row["TargetCount"])
                            : 0,
                        AchievementCount = row.Table.Columns.Contains("AchievementCount") && row["AchievementCount"] != DBNull.Value
                            ? Convert.ToInt32(row["AchievementCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardVisitedNonVisitedDao> GetPinkStarEffectiveVisitRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardVisitedNonVisitedDao>();

            if (programId.GetValueOrDefault() != 31)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PSPVisitedNonVisited_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardVisitedNonVisitedDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        VisitedCount = row.Table.Columns.Contains("VisitedCount") && row["VisitedCount"] != DBNull.Value
                            ? Convert.ToInt32(row["VisitedCount"])
                            : 0,
                        NonVisitedCount = row.Table.Columns.Contains("NonVisitedCount") && row["NonVisitedCount"] != DBNull.Value
                            ? Convert.ToInt32(row["NonVisitedCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardVisitedNonVisitedDao> GetPinkStarPoFoVisitRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardVisitedNonVisitedDao>();

            if (programId.GetValueOrDefault() != 31)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PSPPOFOWiseSingleMultipleVisit_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardVisitedNonVisitedDao
                    {
                        Label = row.Table.Columns.Contains("UserName")
                            ? Convert.ToString(row["UserName"]) ?? string.Empty
                            : string.Empty,
                        VisitedCount = row.Table.Columns.Contains("SingleVisitCount") && row["SingleVisitCount"] != DBNull.Value
                            ? Convert.ToInt32(row["SingleVisitCount"])
                            : 0,
                        NonVisitedCount = row.Table.Columns.Contains("MultipleVisitCount") && row["MultipleVisitCount"] != DBNull.Value
                            ? Convert.ToInt32(row["MultipleVisitCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetPinkStarFcVisitRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_FCwiseVisitTargetAchievement_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "UserName", "FCName", "Label"),
                        TargetCount = GetNullableInt(row, "Target", "TargetCount", "TotalProviderCount"),
                        AchievementCount = GetNullableInt(row, "Achievement", "AchievementCount")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetPinkStarSalesTargetAchievementRows(string productName, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PSPProductSalesTargetAchievement_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@ProductName", productName),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "AreaOfficeName", "Label"),
                        TargetCount = GetNullableInt(row, "TargetCount", "Target"),
                        AchievementCount = GetNullableInt(row, "AchievementCount", "Achievement")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetPinkStarImplantSalesTargetAchievementRows(int? areaOfficeId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_SalesStatusImplantTargetAchievementAreaOfficeWisePinkStar_Dash", new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "AreaOfficeName", "Label"),
                        TargetCount = GetNullableInt(row, "TargetAmount", "TargetCount", "Target"),
                        AchievementCount = GetNullableInt(row, "AchievementAmount", "AchievementCount", "Achievement")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTargetAchievementDao> GetPinkStarIudSalesTargetAchievementRows(int? areaOfficeId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_SalesStatusIUDTargetAchievementAreaOfficeWisePinkStar_Dash", new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTargetAchievementDao
                    {
                        Label = GetString(row, "AreaOfficeName", "Label"),
                        TargetCount = GetNullableInt(row, "TargetAmount", "TargetCount", "Target"),
                        AchievementCount = GetNullableInt(row, "AchievementAmount", "AchievementCount", "Achievement")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetPinkStarActiveRegionRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();

            if (programId.GetValueOrDefault() != 31)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_PSPActiveProvidersByRegion_Dashboard");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int activeProviderCount = 0;

                    if (row.Table.Columns.Contains("ActiveProviderCount") && row["ActiveProviderCount"] != DBNull.Value)
                    {
                        activeProviderCount = Convert.ToInt32(row["ActiveProviderCount"]);
                    }
                    else if (row.Table.Columns.Contains("ProviderCount") && row["ProviderCount"] != DBNull.Value)
                    {
                        activeProviderCount = Convert.ToInt32(row["ProviderCount"]);
                    }
                    else if (row.Table.Columns.Contains("Value") && row["Value"] != DBNull.Value)
                    {
                        activeProviderCount = Convert.ToInt32(row["Value"]);
                    }

                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("RegionName")
                            ? Convert.ToString(row["RegionName"]) ?? string.Empty
                            : row.Table.Columns.Contains("RegionalOfficeName")
                                ? Convert.ToString(row["RegionalOfficeName"]) ?? string.Empty
                                : row.Table.Columns.Contains("Label")
                                    ? Convert.ToString(row["Label"]) ?? string.Empty
                                    : string.Empty,
                        Value = activeProviderCount
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetGreenStarProviderGrowthRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();

            if (programId.GetValueOrDefault() != 30)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_GSPProviderGrowthComparison_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("ProviderCount") && row["ProviderCount"] != DBNull.Value
                            ? Convert.ToInt32(row["ProviderCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetGreenStarBasicTrainingCompletionRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            return GetGreenStarLabelValueRows("sp_GET_GSPBasicTrainingCompletion_Dashboard", programId, fromDate, toDate);
        }

        private List<MainDashboardLabelValueDao> GetGreenStarRefresherTrainingCompletionRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            return GetGreenStarLabelValueRows("sp_GET_GSPRefresherTrainingCompletion_Dashboard", programId, fromDate, toDate);
        }

        private List<MainDashboardDropoutComparisonDao> GetGreenStarDropoutComparisonRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardDropoutComparisonDao>();

            if (programId.GetValueOrDefault() != 30)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_GSPProviderDropoutComparison_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardDropoutComparisonDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        DropoutCount = row.Table.Columns.Contains("DropoutCount") && row["DropoutCount"] != DBNull.Value
                            ? Convert.ToInt32(row["DropoutCount"])
                            : 0,
                        DropoutRate = row.Table.Columns.Contains("DropoutRate") && row["DropoutRate"] != DBNull.Value
                            ? Convert.ToDecimal(row["DropoutRate"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardGreenStarServiceComparisonDao> GetGreenStarServiceComparisonRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardGreenStarServiceComparisonDao>();

            if (programId.GetValueOrDefault() != 30)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_GSPServiceComparison_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardGreenStarServiceComparisonDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        PregnancyCareCount = row.Table.Columns.Contains("PregnancyCareCount") && row["PregnancyCareCount"] != DBNull.Value
                            ? Convert.ToDecimal(row["PregnancyCareCount"])
                            : (row.Table.Columns.Contains("Pregnancy") && row["Pregnancy"] != DBNull.Value
                                ? Convert.ToDecimal(row["Pregnancy"])
                                : 0),
                        GmpCount = row.Table.Columns.Contains("GmpCount") && row["GmpCount"] != DBNull.Value
                            ? Convert.ToDecimal(row["GmpCount"])
                            : (row.Table.Columns.Contains("GMP") && row["GMP"] != DBNull.Value
                                ? Convert.ToDecimal(row["GMP"])
                                : 0),
                        TbReferralCount = row.Table.Columns.Contains("TbReferralCount") && row["TbReferralCount"] != DBNull.Value
                            ? Convert.ToDecimal(row["TbReferralCount"])
                            : (row.Table.Columns.Contains("Tuberculosis") && row["Tuberculosis"] != DBNull.Value
                                ? Convert.ToDecimal(row["Tuberculosis"])
                                : 0),
                        LAPMCount = row.Table.Columns.Contains("LAPMCount") && row["LAPMCount"] != DBNull.Value
                            ? Convert.ToDecimal(row["LAPMCount"])
                            : (row.Table.Columns.Contains("LAPMReferred") && row["LAPMReferred"] != DBNull.Value
                                ? Convert.ToDecimal(row["LAPMReferred"])
                                : 0)
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardGreenStarGsersTrendDao> GetGreenStarGsersTrendRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardGreenStarGsersTrendDao>();

            if (programId.GetValueOrDefault() != 30)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_GSPGSERSReportingTrend_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardGreenStarGsersTrendDao
                    {
                        MonthLabel = row.Table.Columns.Contains("MonthLabel")
                            ? Convert.ToString(row["MonthLabel"]) ?? string.Empty
                            : string.Empty,
                        SubmittedGspPercent = row.Table.Columns.Contains("SubmittedGspPercent") && row["SubmittedGspPercent"] != DBNull.Value
                            ? Convert.ToDecimal(row["SubmittedGspPercent"])
                            : 0,
                        PregnancyCareCount = row.Table.Columns.Contains("PregnancyCareCount") && row["PregnancyCareCount"] != DBNull.Value
                            ? Convert.ToDecimal(row["PregnancyCareCount"])
                            : 0,
                        TbReferralCount = row.Table.Columns.Contains("TbReferralCount") && row["TbReferralCount"] != DBNull.Value
                            ? Convert.ToDecimal(row["TbReferralCount"])
                            : 0,
                        LAPMCount = row.Table.Columns.Contains("LAPMCount") && row["LAPMCount"] != DBNull.Value
                            ? Convert.ToDecimal(row["LAPMCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardVisitedNonVisitedDao> GetGreenStarOutletCoverageRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardVisitedNonVisitedDao>();

            if (programId.GetValueOrDefault() != 30)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_GSPOutletCoverageAnalysis_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardVisitedNonVisitedDao
                    {
                        Label = row.Table.Columns.Contains("ProgramOfficerName")
                            ? Convert.ToString(row["ProgramOfficerName"]) ?? string.Empty
                            : string.Empty,
                        VisitedCount = row.Table.Columns.Contains("VisitedCount") && row["VisitedCount"] != DBNull.Value
                            ? Convert.ToInt32(row["VisitedCount"])
                            : 0,
                        NonVisitedCount = row.Table.Columns.Contains("NonVisitedCount") && row["NonVisitedCount"] != DBNull.Value
                            ? Convert.ToInt32(row["NonVisitedCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetGreenStarLabelValueRows(string procedureName, int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();

            if (programId.GetValueOrDefault() != 30)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(procedureName, new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("TrainingCount") && row["TrainingCount"] != DBNull.Value
                            ? Convert.ToInt32(row["TrainingCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardLabelValueDao> GetGreenStarSignboardStatusRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardLabelValueDao>();

            if (programId.GetValueOrDefault() != 30)
            {
                return list;
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_GSPSignboardStatusOverview_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardLabelValueDao
                    {
                        Label = row.Table.Columns.Contains("Label")
                            ? Convert.ToString(row["Label"]) ?? string.Empty
                            : string.Empty,
                        Value = row.Table.Columns.Contains("Value") && row["Value"] != DBNull.Value
                            ? Convert.ToInt32(row["Value"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        public List<SignboardStatusDetailDao> GetGreenStarSignboardStatusDetails(string? status, DateTime? fromDate, DateTime? toDate, int? areaOfficeId, int? districtId, int? thanaId)
        {
            var list = new List<SignboardStatusDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                var dt = db.GetDataTable("sp_GET_GSPSignboardStatusDetail_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@Status", string.IsNullOrWhiteSpace(status) ? (object)DBNull.Value : status.Trim()),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value)
                });
                db.SqlConnectionClose();
                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new SignboardStatusDetailDao
                    {
                        ProviderId = (row.Table.Columns.Contains("ProviderId") && row["ProviderId"] != DBNull.Value) ? Convert.ToInt32(row["ProviderId"]) : 0,
                        ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (Convert.ToString(row["ProviderCode"]) ?? string.Empty) : string.Empty,
                        ProviderName = row.Table.Columns.Contains("ProviderName") ? (Convert.ToString(row["ProviderName"]) ?? string.Empty) : string.Empty,
                        MobileNo = row.Table.Columns.Contains("MobileNo") ? (Convert.ToString(row["MobileNo"]) ?? string.Empty) : string.Empty,
                        SignboardStatus = row.Table.Columns.Contains("SignboardStatus") ? (Convert.ToString(row["SignboardStatus"]) ?? string.Empty) : string.Empty,
                        AssessmentDate = row.Table.Columns.Contains("AssessmentDate") ? (Convert.ToString(row["AssessmentDate"]) ?? string.Empty) : string.Empty,
                        SubmittedDate = (row.Table.Columns.Contains("SubmittedDate") && row["SubmittedDate"] != DBNull.Value) ? Convert.ToDateTime(row["SubmittedDate"]) : null,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") ? (Convert.ToString(row["AreaOfficeName"]) ?? string.Empty) : string.Empty,
                        DistrictName = row.Table.Columns.Contains("DistrictName") ? (Convert.ToString(row["DistrictName"]) ?? string.Empty) : string.Empty,
                        ThanaName = row.Table.Columns.Contains("ThanaName") ? (Convert.ToString(row["ThanaName"]) ?? string.Empty) : string.Empty,
                        PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (Convert.ToString(row["PresentAddress"]) ?? string.Empty) : string.Empty,
                        Outlet = row.Table.Columns.Contains("Outlet") ? (Convert.ToString(row["Outlet"]) ?? string.Empty) : string.Empty,
                        WardOrMarket = row.Table.Columns.Contains("WardOrMarket") ? (Convert.ToString(row["WardOrMarket"]) ?? string.Empty) : string.Empty,
                        SubmittedBy = row.Table.Columns.Contains("SubmittedBy") ? (Convert.ToString(row["SubmittedBy"]) ?? string.Empty) : string.Empty,
                        SubmissionId = (row.Table.Columns.Contains("SubmissionId") && row["SubmissionId"] != DBNull.Value) ? Convert.ToInt32(row["SubmissionId"]) : 0
                    });
                }
                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        public List<MainDashboardBlueStarAreaDistrictDao> GetBlueStarBspCoverageRowsForFilter(int? programId, DateTime? fromDate, DateTime? toDate, int? regionalOfficeId, int? areaOfficeId, int? districtId, int? thanaId)
        {
            return GetBlueStarAreaDistrictRows(programId, fromDate, toDate, regionalOfficeId, areaOfficeId, districtId, thanaId);
        }

        private List<MainDashboardBlueStarAreaDistrictDao> GetBlueStarAreaDistrictRows(int? programId, DateTime? fromDate, DateTime? toDate, int? regionalOfficeId = null, int? areaOfficeId = null, int? districtId = null, int? thanaId = null)
        {
            var list = new List<MainDashboardBlueStarAreaDistrictDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_Dashboard_BSPCoverage", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardBlueStarAreaDistrictDao
                    {
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty,
                        DistrictName = row.Table.Columns.Contains("DistrictName")
                            ? Convert.ToString(row["DistrictName"]) ?? string.Empty
                            : string.Empty,
                        ThanaName = row.Table.Columns.Contains("ThanaName")
                            ? Convert.ToString(row["ThanaName"]) ?? string.Empty
                            : string.Empty,
                        GroupName = row.Table.Columns.Contains("GroupName")
                            ? Convert.ToString(row["GroupName"]) ?? string.Empty
                            : string.Empty,
                        NumberOfBsp = row.Table.Columns.Contains("UniqueVisited") && row["UniqueVisited"] != DBNull.Value
                            ? Convert.ToInt32(row["UniqueVisited"])
                            : 0,
                        MaleCount = row.Table.Columns.Contains("Male") && row["Male"] != DBNull.Value
                            ? Convert.ToInt32(row["Male"])
                            : 0,
                        FemaleCount = row.Table.Columns.Contains("Female") && row["Female"] != DBNull.Value
                            ? Convert.ToInt32(row["Female"])
                            : 0,
                        UrbanCount = row.Table.Columns.Contains("Urban") && row["Urban"] != DBNull.Value
                            ? Convert.ToInt32(row["Urban"])
                            : 0,
                        RuralCount = row.Table.Columns.Contains("Rural") && row["Rural"] != DBNull.Value
                            ? Convert.ToInt32(row["Rural"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        public List<MainDashboardProgramTabDao> GetProgramTabsForUser(int loginUserId)
        {
            var list = new List<MainDashboardProgramTabDao>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_PM_Program_DDL_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", loginUserId),
                    new SqlParameter("@OnlyActive", 1)
                });
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardProgramTabDao
                    {
                        ProgramId = row["ProgramId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ProgramId"]),
                        ProgramName = row["ProgramName"]?.ToString() ?? string.Empty
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private int GetSingleCount(string procedureName, string countColumn, int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(procedureName, new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0 || !dt.Columns.Contains(countColumn)) return 0;
                return dt.Rows[0][countColumn] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0][countColumn]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0;
            }
        }

        private int GetActiveProviderCount(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            return GetSingleCount("sp_GetProgramWiseActiveCount_Dashboard", "ActiveProviderCount", programId, fromDate, toDate);
        }

        private int GetCurrentActiveProviderCount(int? programId)
        {
            return GetSingleCountByProgram("sp_GetProgramWiseCurrentActiveCount_Dashboard", "ActiveProviderCount", programId);
        }

        private int GetSingleCountByProgram(string procedureName, string countColumn, int? programId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable(procedureName, new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0 || !dt.Columns.Contains(countColumn)) return 0;
                return dt.Rows[0][countColumn] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0][countColumn]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0;
            }
        }

        private (int TotalVisits, int UniqueVisited, int MultipleVisitProviders) GetUniqueVisitedCounts(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_Dashboard_UniqueVisitedCounts", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return (0, 0, 0);
                }

                var row = dt.Rows[0];
                int totalVisits = row.Table.Columns.Contains("TotalVisits") && row["TotalVisits"] != DBNull.Value
                    ? Convert.ToInt32(row["TotalVisits"])
                    : 0;
                int uniqueVisited = row.Table.Columns.Contains("UniqueVisited") && row["UniqueVisited"] != DBNull.Value
                    ? Convert.ToInt32(row["UniqueVisited"])
                    : 0;
                int multipleVisited = row.Table.Columns.Contains("MultipleVisitProviders") && row["MultipleVisitProviders"] != DBNull.Value
                    ? Convert.ToInt32(row["MultipleVisitProviders"])
                    : 0;

                return (totalVisits, uniqueVisited, multipleVisited);
            }
            catch
            {
                db.SqlConnectionClose(true);
                return (0, 0, 0);
            }
        }

        private List<MainDashboardDropoutAreaOfficeDao> GetDropoutAreaRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardDropoutAreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_BSPDropoutByAreaOffice_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardDropoutAreaOfficeDao
                    {
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty,
                        DropoutCount = row.Table.Columns.Contains("DropoutCount") && row["DropoutCount"] != DBNull.Value
                            ? Convert.ToInt32(row["DropoutCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTrainingAreaOfficeDao> GetBasicTrainingAreaRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTrainingAreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_BSPBasicTrainingByAreaOffice_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTrainingAreaOfficeDao
                    {
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty,
                        TrainingCount = row.Table.Columns.Contains("TrainingCount") && row["TrainingCount"] != DBNull.Value
                            ? Convert.ToInt32(row["TrainingCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }

        private List<MainDashboardTrainingAreaOfficeDao> GetRefresherTrainingAreaRows(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<MainDashboardTrainingAreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var dt = db.GetDataTable("sp_GET_BSPRefresherTrainingByAreaOffice_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardTrainingAreaOfficeDao
                    {
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty,
                        TrainingCount = row.Table.Columns.Contains("TrainingCount") && row["TrainingCount"] != DBNull.Value
                            ? Convert.ToInt32(row["TrainingCount"])
                            : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return list;
            }
        }
    }
}
