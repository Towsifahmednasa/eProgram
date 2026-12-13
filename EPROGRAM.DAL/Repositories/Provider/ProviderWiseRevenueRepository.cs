using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProviderWiseRevenueRepository
    {
        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            var users = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value)
                };

                DataTable? table = db.GetDataTable("sp_GetProgramWiseUserDropdown", parameters);
                db.SqlConnectionClose();

                if (table == null)
                    return users;

                foreach (DataRow row in table.Rows)
                {
                    users.Add(new AuthUserDao
                    {
                        UserId = GetInt(row, "UserId"),
                        UserName = GetString(row, "UserName")
                    });
                }

                return users;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProviderWiseRevenueDao> GetList(
            int? userId,
            int? programId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var rows = new List<ProviderWiseRevenueDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                };

                DataTable? table = db.GetDataTable("sp_ProviderWiseRevenue_GetList", parameters);
                db.SqlConnectionClose();

                if (table == null)
                    return rows;

                foreach (DataRow row in table.Rows)
                {
                    rows.Add(new ProviderWiseRevenueDao
                    {
                        ProviderId = GetInt(row, "ProviderId"),
                        ProviderCode = GetString(row, "ProviderCode"),
                        ProviderName = GetString(row, "ProviderName"),
                        Phone = GetString(row, "Phone", "MobileNo"),
                        ProgramId = GetNullableInt(row, "ProgramId"),
                        ProgramName = GetString(row, "ProgramName"),
                        DivisionalOfficeId = GetNullableInt(row, "DivisionalOfficeId"),
                        DivisionalOfficeName = GetString(row, "DivisionalOfficeName"),
                        RegionalOfficeId = GetNullableInt(row, "RegionalOfficeId"),
                        RegionalOfficeName = GetString(row, "RegionalOfficeName"),
                        AreaOfficeId = GetNullableInt(row, "AreaOfficeId"),
                        AreaOfficeName = GetString(row, "AreaOfficeName"),
                        EPharmaRevenue = GetDecimal(row, "EPharmaRevenue"),
                        ESalesRevenue = GetDecimal(row, "ESalesRevenue"),
                        TotalRevenue = GetDecimal(row, "TotalRevenue")
                    });
                }

                return rows;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static string GetString(DataRow row, params string[] columns)
        {
            foreach (string column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToString(row[column]) ?? string.Empty;
            }

            return string.Empty;
        }

        private static int GetInt(DataRow row, string column)
        {
            return GetNullableInt(row, column) ?? 0;
        }

        private static int? GetNullableInt(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return null;

            return Convert.ToInt32(row[column]);
        }

        private static decimal GetDecimal(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return 0m;

            return Convert.ToDecimal(row[column]);
        }
    }
}
