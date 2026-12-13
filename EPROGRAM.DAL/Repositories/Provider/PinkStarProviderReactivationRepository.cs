using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class PinkStarProviderReactivationRepository
    {
        public List<PinkStarInactiveProviderRowDao> GetInactiveList(
            int? areaOfficeId = null,
            int? districtId = null,
            int? thanaId = null,
            string? searchTerm = null)
        {
            var list = new List<PinkStarInactiveProviderRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@SearchTerm", (object?)searchTerm ?? DBNull.Value)
                };

                DataTable? table = db.GetDataTable("sp_PinkStar_Provider_GetInactiveList", parameters);
                db.SqlConnectionClose();

                if (table == null)
                    return list;

                foreach (DataRow row in table.Rows)
                {
                    list.Add(new PinkStarInactiveProviderRowDao
                    {
                        ProviderId = GetInt(row, "ProviderId"),
                        ProviderCode = GetString(row, "ProviderCode"),
                        ProviderName = GetString(row, "ProviderName"),
                        MobileNo = GetString(row, "MobileNo"),
                        PresentAddress = GetString(row, "PresentAddress"),
                        ProgramId = GetInt(row, "ProgramId"),
                        ProgramName = GetString(row, "ProgramName"),
                        ThanaId = GetNullableInt(row, "ThanaId"),
                        ThanaName = GetString(row, "ThanaName"),
                        DistrictId = GetNullableInt(row, "DistrictId"),
                        DistrictName = GetString(row, "DistrictName"),
                        AreaOfficeId = GetNullableInt(row, "AreaOfficeId"),
                        AreaOfficeName = GetString(row, "AreaOfficeName"),
                        IsActive = GetBool(row, "IsActive"),
                        InactiveReason = GetString(row, "InactiveReason"),
                        InactiveDateTime = GetNullableDate(row, "InactiveDateTime"),
                        IsDropout = GetBool(row, "IsDropout"),
                        DropoutRemarks = GetString(row, "DropoutRemarks"),
                        ApprovalStatus = GetString(row, "ApprovalStatus")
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

        public bool Reactivate(PinkStarProviderReactivationRequestDao request, int reactivatedBy)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderId", request.ProviderId),
                    new SqlParameter("@ReactivationDate", request.ReactivationDate),
                    new SqlParameter("@ReactivationReason", (object?)request.ReactivationReason ?? DBNull.Value),
                    new SqlParameter("@Remarks", (object?)request.Remarks ?? DBNull.Value),
                    new SqlParameter("@ReactivatedBy", reactivatedBy)
                };

                DataTable? dt = db.GetDataTable("sp_PinkStar_Provider_Reactivate", parameters);
                db.SqlConnectionClose();

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0]["Success"]) == 1;
                }

                return false;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<PinkStarProviderReactivationLogDao> GetReactivationHistory(int? providerId = null)
        {
            var list = new List<PinkStarProviderReactivationLogDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderId", (object?)providerId ?? DBNull.Value)
                };

                DataTable? table = db.GetDataTable("sp_PinkStar_Provider_GetReactivationHistory", parameters);
                db.SqlConnectionClose();

                if (table == null)
                    return list;

                foreach (DataRow row in table.Rows)
                {
                    list.Add(new PinkStarProviderReactivationLogDao
                    {
                        ReactivationLogId = GetInt(row, "ReactivationLogId"),
                        ProviderId = GetInt(row, "ProviderId"),
                        ProviderCode = GetString(row, "ProviderCode"),
                        ProviderName = GetString(row, "ProviderName"),
                        ProgramId = GetInt(row, "ProgramId"),
                        PreviousStatus = GetBool(row, "PreviousStatus"),
                        NewStatus = GetBool(row, "NewStatus"),
                        DropoutDate = GetNullableDate(row, "DropoutDate"),
                        DropoutReason = GetString(row, "DropoutReason"),
                        ReactivationDate = GetDateTime(row, "ReactivationDate"),
                        ReactivationReason = GetString(row, "ReactivationReason"),
                        Remarks = GetString(row, "Remarks"),
                        ReactivatedBy = GetInt(row, "ReactivatedBy"),
                        ReactivatedByName = GetString(row, "ReactivatedByName"),
                        ReactivatedDateTime = GetDateTime(row, "ReactivatedDateTime")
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

        private static int GetInt(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToInt32(row[name]) : 0;
        }

        private static int? GetNullableInt(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToInt32(row[name]) : null;
        }

        private static bool GetBool(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value && Convert.ToBoolean(row[name]);
        }

        private static string GetString(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToString(row[name]) ?? string.Empty : string.Empty;
        }

        private static DateTime? GetNullableDate(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToDateTime(row[name]) : null;
        }

        private static DateTime GetDateTime(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToDateTime(row[name]) : DateTime.MinValue;
        }
    }
}
