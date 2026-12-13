using System;
using System.Data;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.AppUpdate;

namespace EPROGRAM.DAL.Repositories.AppUpdate
{
    public class AppUpdateInfoRepository
    {
        public AppUpdateInfoDao? GetLatestActive()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_WebAPI_AppUpdateInfo");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return null;
                }

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static AppUpdateInfoDao MapRow(DataRow row)
        {
            return new AppUpdateInfoDao
            {
                APK_Name = GetString(row, "APK_Name"),
                VersionName = GetString(row, "VersionName"),
                VersionCode = GetInt(row, "VersionCode"),
                Message = GetString(row, "Message"),
                DownloadUrl = GetString(row, "DownloadUrl"),
                ForceUpdate = GetBoolean(row, "ForceUpdate")
            };
        }

        private static string GetString(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToString(row[columnName]) ?? string.Empty
                : string.Empty;
        }

        private static int GetInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : 0;
        }

        private static bool GetBoolean(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                && Convert.ToBoolean(row[columnName]);
        }
    }
}
