using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Repositories.Dashboard
{
    public class FieldForceDashboardRepository
    {
        public List<FieldForceDashboardListDao> GetProviderVisitCounts()
        {
            var list = new List<FieldForceDashboardListDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_Dashboard_ProviderVisitCounts", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new FieldForceDashboardListDao
                    {
                        GroupName = GetString(row, "GroupName"),
                        StartingMonthId = GetNullableInt(row, "StartingMonthId"),
                        ReportingCycleMonths = GetNullableInt(row, "ReportingCycleMonths"),
                        TotalProvider = GetInt(row, "TotalProvider"),
                        TotalVisited = GetInt(row, "TotalVisited"),
                        UniqueVisited = GetInt(row, "UniqueVisited"),
                        VisitPending = GetInt(row, "VisitPending"),
                        UniqueVisitPending = GetInt(row, "UniqueVisitPending")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public TeleJiggashaDashboardDataDao GetTeleJiggashaDashboardData()
        {
            return new TeleJiggashaDashboardDataDao
            {
                Overview = GetTeleJiggashaOverview(),
                MonthlyCallStatus = GetTeleJiggashaMonthlyCallStatus(),
                CallerGenderSummary = GetTeleJiggashaCategorySummary("sp_GET_Dashboard_TeleJiggasha_CallersGenderSummary"),
                CallerGenderMonthly = GetTeleJiggashaGenderMonthly(),
                MaritalStatusSummary = GetTeleJiggashaCategorySummary("sp_GET_Dashboard_TeleJiggasha_MaritalStatusSummary"),
                MaritalStatusMonthly = GetTeleJiggashaMaritalMonthly(),
                EducationLevelSummary = GetTeleJiggashaCategorySummary("sp_GET_Dashboard_TeleJiggasha_EducationLevelSummary"),
                OccupationSummary = GetTeleJiggashaCategorySummary("sp_GET_Dashboard_TeleJiggasha_AreaOfCounseling"),
                AgeCategorySummary = GetTeleJiggashaCategorySummary("sp_GET_Dashboard_TeleJiggasha_AgeCategorySummary"),
                CounselorSelectionSummary = GetTeleJiggashaCategorySummary("sp_GET_Dashboard_TeleJiggasha_CounselorSelectionSummary")
            };
        }

        public TeleJiggashaDashboardOverviewDao GetTeleJiggashaOverview()
        {
            var dao = new TeleJiggashaDashboardOverviewDao();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_Overview");
            if (dt == null || dt.Rows.Count == 0) return dao;

            DataRow row = dt.Rows[0];
            dao.TotalCalls = GetInt(row, "TotalCalls");
            dao.InboundCalls = GetInt(row, "InboundCalls");
            dao.OutboundCalls = GetInt(row, "OutboundCalls");
            dao.CurrentMonthCalls = GetInt(row, "CurrentMonthCalls");
            return dao;
        }

        public List<TeleJiggashaMonthlyCallStatusDao> GetTeleJiggashaMonthlyCallStatus()
        {
            var list = new List<TeleJiggashaMonthlyCallStatusDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_MonthlyCallStatus");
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

        public List<TeleJiggashaCategorySummaryDao> GetTeleJiggashaCategorySummary(string procedureName)
        {
            var list = new List<TeleJiggashaCategorySummaryDao>();
            DataTable? dt = GetDataTableBySp(procedureName);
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

        public List<TeleJiggashaGenderMonthlyDao> GetTeleJiggashaGenderMonthly()
        {
            var list = new List<TeleJiggashaGenderMonthlyDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_CallersGenderMonthly");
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

        public List<TeleJiggashaMaritalMonthlyDao> GetTeleJiggashaMaritalMonthly()
        {
            var list = new List<TeleJiggashaMaritalMonthlyDao>();
            DataTable? dt = GetDataTableBySp("sp_GET_Dashboard_TeleJiggasha_MaritalStatusMonthly");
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

        private DataTable? GetDataTableBySp(string procedureName)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable(procedureName, new List<SqlParameter>());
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

        private static int? GetNullableInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : (int?)null;
        }

        private static decimal GetDecimal(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToDecimal(row[columnName])
                : 0m;
        }
    }
}
