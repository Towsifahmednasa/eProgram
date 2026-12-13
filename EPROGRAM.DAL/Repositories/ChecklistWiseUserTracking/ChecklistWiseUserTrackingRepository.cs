using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ChecklistWiseUserTracking;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.ChecklistWiseUserTracking
{
    public class ChecklistWiseUserTrackingRepository
    {
        public List<ChecklistWiseUserTrackingDao> GetTracking(int userId, DateTime fromDate, DateTime toDate)
        {
            var list = new List<ChecklistWiseUserTrackingDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@FromDate", fromDate),
                    new SqlParameter("@ToDate", toDate)
                };

                DataTable? dt = db.GetDataTable("sp_GET_ChecklistWiseUserTracking", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ChecklistWiseUserTrackingDao
                    {
                        TrackingId = GetInt(row, "TrackingId") ?? 0,
                        UserId = GetInt(row, "UserId") ?? 0,
                        LatValue = GetString(row, "LatValue") ?? string.Empty,
                        LongValue = GetString(row, "LongValue") ?? string.Empty,
                        LatLong = GetString(row, "LatLong") ?? string.Empty,
                        AddressName = GetString(row, "AddressName"),
                        Time = GetString(row, "Time"),
                        TrackDate = GetDate(row, "TrackDate"),
                        ServerDate = GetDate(row, "ServerDate"),
                        ProviderName = GetString(row, "ProviderName"),
                        ProviderCode = GetString(row, "ProviderCode"),
                        MobileNo = GetString(row, "MobileNo"),
                        SetName = GetString(row, "SetName")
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

        private static DateTime? GetDate(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            var val = row[columnName];
            if (val is DateTime dt) return dt;
            if (val is string s && DateTime.TryParse(s, out var parsed)) return parsed;
            return null;
        }

        private static int? GetInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            var val = row[columnName];
            if (val is int i) return i;
            if (val is long l) return (int)l;
            if (val is short sh) return (int)sh;
            if (val is byte b) return (int)b;
            if (int.TryParse(Convert.ToString(val), out var parsed)) return parsed;
            return null;
        }

        private static string? GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            return Convert.ToString(row[columnName]);
        }
    }
}
