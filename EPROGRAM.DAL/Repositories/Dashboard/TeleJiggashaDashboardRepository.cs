using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Repositories.Dashboard
{
    public class TeleJiggashaDashboardRepository
    {
        public TeleJiggashaDashboardDataDao GetDashboardData(DateTime? fromDate, DateTime? toDate)
        {
            var areaOfCounseling = GetCategorySummary("sp_GET_Dashboard_TeleJiggasha_AreaOfCounseling", fromDate, toDate);
            return new TeleJiggashaDashboardDataDao
            {
                Overview = GetOverview(fromDate, toDate),
                MonthlyCallStatus = GetMonthlyCallStatus(fromDate, toDate),
                CallerGenderSummary = GetCategorySummary("sp_GET_Dashboard_TeleJiggasha_CallersGenderSummary", fromDate, toDate),
                CallerGenderMonthly = GetGenderMonthly(fromDate, toDate),
                MaritalStatusSummary = GetCategorySummary("sp_GET_Dashboard_TeleJiggasha_MaritalStatusSummary", fromDate, toDate),
                MaritalStatusMonthly = GetMaritalMonthly(fromDate, toDate),
                EducationLevelSummary = GetCategorySummary("sp_GET_Dashboard_TeleJiggasha_EducationLevelSummary", fromDate, toDate),
                OccupationSummary = areaOfCounseling,
                AreaOfCounselingRows = areaOfCounseling,
                AgeCategorySummary = GetCategorySummary("sp_GET_Dashboard_TeleJiggasha_AgeCategorySummary", fromDate, toDate),
                CounselorSelectionSummary = GetCategorySummary("sp_GET_Dashboard_TeleJiggasha_CounselorSelectionSummary", fromDate, toDate),
                MessagingStatusRows = GetMessagingStatusRows(fromDate, toDate),
                NetworkWiseOutboundSurveyRows = GetNetworkWiseOutboundSurveyRows(fromDate, toDate),
                CallStatusPregnantWomenRows = GetCallStatusPregnantWomenRows(fromDate, toDate)
            };
        }

        public TeleJiggashaDashboardOverviewDao GetOverview(DateTime? fromDate, DateTime? toDate)
        {
            var dao = new TeleJiggashaDashboardOverviewDao();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_Overview", CreateDateParameters(fromDate, toDate));
            if (dt == null || dt.Rows.Count == 0) return dao;

            DataRow row = dt.Rows[0];
            dao.TotalCalls = GetInt(row, "TotalCalls");
            dao.InboundCalls = GetInt(row, "InboundCalls");
            dao.OutboundCalls = GetInt(row, "OutboundCalls");
            dao.CurrentMonthCalls = GetInt(row, "CurrentMonthCalls");
            return dao;
        }

        public List<TeleJiggashaMonthlyCallStatusDao> GetMonthlyCallStatus(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<TeleJiggashaMonthlyCallStatusDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_MonthlyCallStatus", CreateDateParameters(fromDate, toDate));
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TeleJiggashaMonthlyCallStatusDao
                {
                    MonthLabel = GetString(row, "MonthLabel"),
                    MaleCounselor = GetInt(row, "MaleCounselor"),
                    FemaleCounselor = GetInt(row, "FemaleCounselor"),
                    TotalCalls = GetInt(row, "TotalCalls"),
                    InboundCalls = GetInt(row, "InboundCalls"),
                    OutboundCalls = GetInt(row, "OutboundCalls")
                });
            }

            return list;
        }

        public List<TeleJiggashaCategorySummaryDao> GetCategorySummary(string procedureName, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<TeleJiggashaCategorySummaryDao>();
            DataTable? dt = GetDataTableBySp(procedureName, CreateDateParameters(fromDate, toDate));
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TeleJiggashaCategorySummaryDao
                {
                    CategoryName = GetString(row, "CategoryName"),
                    TotalCount = GetInt(row, "TotalCount"),
                    Percentage = GetDecimal(row, "Percentage")
                });
            }

            return list;
        }

        public List<TeleJiggashaGenderMonthlyDao> GetGenderMonthly(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<TeleJiggashaGenderMonthlyDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_CallersGenderMonthly", CreateDateParameters(fromDate, toDate));
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TeleJiggashaGenderMonthlyDao
                {
                    MonthLabel = GetString(row, "MonthLabel"),
                    MaleCount = GetInt(row, "MaleCount"),
                    FemaleCount = GetInt(row, "FemaleCount"),
                    TotalCount = GetInt(row, "TotalCount")
                });
            }

            return list;
        }

        public List<TeleJiggashaMaritalMonthlyDao> GetMaritalMonthly(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<TeleJiggashaMaritalMonthlyDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_MaritalStatusMonthly", CreateDateParameters(fromDate, toDate));
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TeleJiggashaMaritalMonthlyDao
                {
                    MonthLabel = GetString(row, "MonthLabel"),
                    MarriedCount = GetInt(row, "MarriedCount"),
                    UnmarriedCount = GetInt(row, "UnmarriedCount"),
                    NoResponseCount = GetInt(row, "NoResponseCount"),
                    TotalCount = GetInt(row, "TotalCount")
                });
            }

            return list;
        }

        public List<TeleJiggashaMessagingStatusDao> GetMessagingStatusRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<TeleJiggashaMessagingStatusDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_MessagingStatus", CreateDateParameters(fromDate, toDate));
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TeleJiggashaMessagingStatusDao
                {
                    MessagingStatusId = GetInt(row, "MessagingStatusId"),
                    ProgramName = GetString(row, "ProgramName"),
                    TypeOfSMSName = GetString(row, "TypeOfSMSName"),
                    ContentOfSMS = GetString(row, "ContentOfSMS"),
                    MessageCount = GetFirstInt(row, "MessageCount", "MassageCount", "TotalMessage", "TotalMessages", "SMSCount"),
                    NoOfPerson = GetFirstInt(row, "NoOfPerson", "NoOfPersons", "PersonCount", "TotalPerson", "TotalPersons"),
                    MonthName = GetString(row, "MonthName"),
                    Year = row.Table.Columns.Contains("Year") && row["Year"] != DBNull.Value
                        ? Convert.ToInt32(row["Year"])
                        : null
                });
            }

            return list;
        }

        public List<TeleJiggashaNetworkWiseOutboundSurveyDao> GetNetworkWiseOutboundSurveyRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<TeleJiggashaNetworkWiseOutboundSurveyDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_NetworkWiseOutboundSurvey", CreateDateParameters(fromDate, toDate));
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TeleJiggashaNetworkWiseOutboundSurveyDao
                {
                    NetworkWiseOutboundSurveyId = GetInt(row, "NetworkWiseOutboundSurveyId"),
                    ProgramName = GetString(row, "ProgramName"),
                    SampleSize = row.Table.Columns.Contains("SampleSize") && row["SampleSize"] != DBNull.Value ? Convert.ToInt32(row["SampleSize"]) : null,
                    ObjectiveOfSurvey = GetString(row, "ObjectiveOfSurvey"),
                    Findings = GetString(row, "Findings"),
                    MonthName = GetString(row, "MonthName"),
                    Year = row.Table.Columns.Contains("Year") && row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : null
                });
            }

            return list;
        }

        public List<TeleJiggashaCallStatusPregnantWomenDao> GetCallStatusPregnantWomenRows(DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<TeleJiggashaCallStatusPregnantWomenDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_CallStatusPregnantWomen", CreateDateParameters(fromDate, toDate));
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TeleJiggashaCallStatusPregnantWomenDao
                {
                    CallStatusPregnantWomenId = GetInt(row, "CallStatusPregnantWomenId"),
                    MonthName = GetString(row, "MonthName"),
                    Year = row.Table.Columns.Contains("Year") && row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : null,
                    MonthLabel = GetString(row, "MonthLabel"),
                    FirstFollowUp = GetInt(row, "FirstFollowUp"),
                    SecondFollowUp = GetInt(row, "SecondFollowUp"),
                    ThirdFollowUp = GetInt(row, "ThirdFollowUp"),
                    FourthFollowUp = GetInt(row, "FourthFollowUp"),
                    FifthFollowUp = GetInt(row, "FifthFollowUp"),
                    SixthFollowUp = GetInt(row, "SixthFollowUp")
                });
            }

            return list;
        }

        private static List<SqlParameter> CreateDateParameters(DateTime? fromDate, DateTime? toDate)
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
            };
        }

        private DataTable? GetDataTableBySp(string procedureName, List<SqlParameter> parameters)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable(procedureName, parameters);
                db.SqlConnectionClose();
                return dt;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static string GetString(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) ? (row[columnName]?.ToString() ?? string.Empty) : string.Empty;
        }

        private static int GetInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : 0;
        }

        private static int GetFirstInt(DataRow row, params string[] columnNames)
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

        private static decimal GetDecimal(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToDecimal(row[columnName])
                : 0m;
        }
    }
}
