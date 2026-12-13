using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Provider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProviderDropoutReasonRepository
    {
        public List<ProviderDropoutReasonDao> GetAll()
        {
            var list = new List<ProviderDropoutReasonDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProviderDropoutReason_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public ProviderDropoutReasonDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DropoutReasonId", id)
                };

                DataTable? dt = db.GetDataTable("sp_ProviderDropoutReason_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(ProviderDropoutReasonDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DropoutReasonName", (object?)entity.DropoutReasonName?.Trim() ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
                };

                int id = db.SaveDataReturnPrimaryKey("sp_ProviderDropoutReason_Insert", param);
                db.SqlConnectionClose();
                return id;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(ProviderDropoutReasonDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DropoutReasonId", entity.DropoutReasonId),
                    new SqlParameter("@DropoutReasonName", (object?)entity.DropoutReasonName?.Trim() ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_ProviderDropoutReason_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(string dropoutReasonName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DropoutReasonName", (object?)dropoutReasonName?.Trim() ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_ProviderDropoutReason_IsNameExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool HasLinkedRequests(int dropoutReasonId)
        {
            var item = GetById(dropoutReasonId);
            return item != null && (item.HasLinkedRequests || item.LinkedRequestCount > 0);
        }

        private ProviderDropoutReasonDao MapRow(DataRow row)
        {
            return new ProviderDropoutReasonDao
            {
                DropoutReasonId = row.Field<int>("DropoutReasonId"),
                DropoutReasonName = row.Field<string>("DropoutReasonName") ?? string.Empty,
                IsActive = row.Table.Columns.Contains("IsActive") && row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]),
                CreatedAt = row.Table.Columns.Contains("CreatedAt") && row["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(row["CreatedAt"]) : null,
                EntryBy = row.Table.Columns.Contains("EntryBy") && row["EntryBy"] != DBNull.Value ? Convert.ToInt32(row["EntryBy"]) : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") && row["EntryDate"] != DBNull.Value ? Convert.ToDateTime(row["EntryDate"]) : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") && row["UpdateBy"] != DBNull.Value ? Convert.ToInt32(row["UpdateBy"]) : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") && row["UpdateDate"] != DBNull.Value ? Convert.ToDateTime(row["UpdateDate"]) : null,
                LinkedRequestCount = row.Table.Columns.Contains("LinkedRequestCount") && row["LinkedRequestCount"] != DBNull.Value ? Convert.ToInt32(row["LinkedRequestCount"]) : 0,
                HasLinkedRequests = row.Table.Columns.Contains("HasLinkedRequests") && row["HasLinkedRequests"] != DBNull.Value && Convert.ToBoolean(row["HasLinkedRequests"])
            };
        }
    }
}
