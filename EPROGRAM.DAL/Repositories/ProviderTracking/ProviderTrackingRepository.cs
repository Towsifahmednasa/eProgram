using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProviderTracking;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAL.Repositories.Provider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.ProviderTracking
{
    public class ProviderTrackingRepository
    {
        private readonly ProviderMasterRepository _masterRepo;

        public ProviderTrackingRepository()
        {
            _masterRepo = new ProviderMasterRepository();
        }

        public List<ProviderTrackingDao> GetTracking(string programIds)
        {
            var list = new List<ProviderTrackingDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramIds", (object?)programIds ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_GET_ProviderTracking", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderTrackingDao
                    {
                        TrackingId = GetInt(row, "TrackingId") ?? 0,
                        LatValue = GetString(row, "LatValue") ?? string.Empty,
                        LongValue = GetString(row, "LongValue") ?? string.Empty,
                        LatLong = GetString(row, "LatLong") ?? string.Empty,
                        AddressName = GetString(row, "AddressName"),
                        ProviderId = GetInt(row, "TrackingId") ?? 0,
                        ProviderName = GetString(row, "ProviderName"),
                        ProviderCode = GetString(row, "ProviderCode"),
                        MobileNo = GetString(row, "MobileNo"),
                        ProgramName = GetString(row, "ProgramName")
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

        public List<ProgramDDLDao> GetProgramDDL()
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PM_ProviderTrackingProgram_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId") && row["ProgramId"] != DBNull.Value
                            ? Convert.ToInt32(row["ProgramId"])
                            : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName") && row["ProgramName"] != DBNull.Value
                            ? Convert.ToString(row["ProgramName"]) ?? string.Empty
                            : string.Empty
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
