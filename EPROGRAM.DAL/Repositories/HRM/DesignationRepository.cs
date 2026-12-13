using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.HRM;

namespace EPROGRAM.DAL.Repositories.HRM
{
    public class DesignationRepository
    {
        // ==================== READ ====================

        public List<DesignationDao> GetAll(bool onlyActive)
        {
            var list = new List<DesignationDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive)
                };

                DataTable? dt = db.GetDataTable("sp_HRM_Designation_GetAll", param);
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

        public DesignationDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DesignationId", id)
                };

                DataTable? dt = db.GetDataTable("sp_HRM_Designation_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ==================== WRITE ====================

        public int Insert(DesignationDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DesignationName", entity.DesignationName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
                };

                // SP sets EntryDateTime = GETDATE()
                int newId = db.SaveDataReturnPrimaryKey("sp_HRM_Designation_Insert", param);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(DesignationDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DesignationId", entity.DesignationId),
                    new SqlParameter("@DesignationName", entity.DesignationName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                // If SP raises error (trying to inactivate while active users exist), it will throw here.
                bool ok = db.UpdateData("sp_HRM_Designation_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        /// <summary>
        /// Soft delete → IsActive = 0 (allowed when users exist but all are inactive).
        /// </summary>
        public bool SoftDelete(int id, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DesignationId", id),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData("sp_HRM_Designation_SoftDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        /// <summary>
        /// Hard delete → physical delete (allowed only when no user uses this designation).
        /// </summary>
        public bool HardDelete(int id)
        {
            // You can create a tiny SP: sp_HRM_Designation_HardDelete(@DesignationId)
            // or reuse a generic DeleteData on a SP that runs DELETE ... WHERE DesignationId=@id
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DesignationId", id)
                };

                bool ok = db.DeleteData("sp_HRM_Designation_HardDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        /// <summary>
        /// Smart delete decision (HARD / SOFT / BLOCK) using the same rules as Divisional Office.
        /// Returns (ok, mode, message).
        /// </summary>
        public (bool ok, string mode, string message) DeleteSmart(int id, int performedBy)
        {
            var data = GetById(id);
            if (data == null)
                return (false, "BLOCK", "Designation not found.");

            // If no user uses it → HARD
            if (!data.HasUser)
            {
                bool hard = HardDelete(id);
                return hard
                    ? (true, "HARD", "Designation deleted successfully.")
                    : (false, "BLOCK", "Delete failed.");
            }

            // Users exist: if any active user → BLOCK
            if (data.HasActiveUser)
                return (false, "BLOCK", "Active users are linked with this designation. Inactivate/reassign them first.");

            // Users exist but all inactive → SOFT
            bool soft = SoftDelete(id, performedBy);
            return soft
                ? (true, "SOFT", "Designation inactivated successfully.")
                : (false, "BLOCK", "Inactivation failed.");
        }

        // ==================== UTIL ====================

        public bool IsNameExists(string name, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DesignationName", (object?)name ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_HRM_Designation_IsNameExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private DesignationDao MapRow(DataRow row)
        {
            return new DesignationDao
            {
                DesignationId = row.Field<int>("DesignationId"),
                DesignationName = row.Field<string>("DesignationName") ?? string.Empty,
                IsActive = row.Field<bool>("IsActive"),
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row.Field<DateTime>("EntryDateTime"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null,

                // coming from GetAll/GetById SPs
                HasUser = row.Table.Columns.Contains("HasUser") ? Convert.ToBoolean(row["HasUser"]) : false,
                HasActiveUser = row.Table.Columns.Contains("HasActiveUser") ? Convert.ToBoolean(row["HasActiveUser"]) : false
            };
        }
    }
}
