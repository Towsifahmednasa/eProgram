using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProviderGroupRepository
    {
        public List<ProviderGroupDao> GetAll(bool onlyActive)
        {
            var list = new List<ProviderGroupDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@OnlyActive", onlyActive) };
                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroup_GetAll", param);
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

        public List<ProviderGroupDao> GetDropdown(bool onlyActive)
        {
            var list = new List<ProviderGroupDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@OnlyActive", onlyActive) };
                DataTable? dt = db.GetDataTable("sp_PM_WorkingWithOtherGroup_DDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderGroupDao
                    {
                        ProviderGroupId = row.Field<int>("ProgramId"),
                        ProviderGroupName = row.Field<string>("ProgramShortName") ?? string.Empty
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

        public ProviderGroupDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@ProviderGroupId", id) };
                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroup_GetById", param);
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

        public int Insert(ProviderGroupDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
            {
                new SqlParameter("@ProviderGroupName", entity.ProviderGroupName),
                new SqlParameter("@ShortName", entity.ShortName),
                new SqlParameter("@ProviderGroupCode", (object?)entity.ProviderGroupCode ?? DBNull.Value),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value),
                new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

                db.SaveData("sp_PM_ProviderGroup_Insert", p);
                db.SqlConnectionClose();

                return Convert.ToInt32(p.Last().Value);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(ProviderGroupDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
            {
                new SqlParameter("@ProviderGroupId", entity.ProviderGroupId),
                new SqlParameter("@ProviderGroupName", entity.ProviderGroupName),
                new SqlParameter("@ShortName", entity.ShortName),
                new SqlParameter("@ProviderGroupCode", (object?)entity.ProviderGroupCode ?? DBNull.Value),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
            };

                bool ok = db.UpdateData("sp_PM_ProviderGroup_Update", p);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SoftDelete(int id, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
            {
                new SqlParameter("@ProviderGroupId", id),
                new SqlParameter("@UpdateBy", userId)
            };

                bool ok = db.UpdateData("sp_PM_ProviderGroup_SoftDelete", p);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public (bool ok, string mode, string message) DeleteSmart(int id, int performedBy)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
            {
                new SqlParameter("@ProviderGroupId", id),
                new SqlParameter("@PerformedBy", performedBy),
                new SqlParameter("@ResultCode", SqlDbType.VarChar, 10) { Direction = ParameterDirection.Output },
                new SqlParameter("@Message", SqlDbType.NVarChar, 300) { Direction = ParameterDirection.Output }
            };

                db.DeleteData("sp_PM_ProviderGroup_Delete", p);
                db.SqlConnectionClose();

                string mode = Convert.ToString(p[2].Value) ?? "BLOCK";
                string msg = Convert.ToString(p[3].Value) ?? "Operation failed.";

                // HARD/SOFT is success; BLOCK is failure mode
                bool ok = (mode == "HARD" || mode == "SOFT");
                return (ok, mode, msg);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(string name, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
            {
                new SqlParameter("@ProviderGroupName", (object?)name ?? DBNull.Value),
                new SqlParameter("@ExcludeId", excludeId)
            };

                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroup_IsNameExists", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                // Your SP returns 1 row with IsExists
                return Convert.ToInt32(dt.Rows[0]["IsExists"]) == 1;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ProviderGroupDao MapRow(DataRow row)
        {
            return new ProviderGroupDao
            {
                ProviderGroupId = row.Field<int>("ProviderGroupId"),
                ProviderGroupName = row.Field<string>("ProviderGroupName") ?? "",
                ShortName = row.Field<string>("ShortName") ?? "",
                ProviderGroupCode = row.Table.Columns.Contains("ProviderGroupCode") ? row.Field<string?>("ProviderGroupCode") : null,
                IsActive = row.Field<bool>("IsActive"),

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Field<DateTime>("EntryDate"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null,

                HasProgram = row.Table.Columns.Contains("HasProgram") ? Convert.ToBoolean(row["HasProgram"]) : false,
                HasActiveProgram = row.Table.Columns.Contains("HasActiveProgram") ? Convert.ToBoolean(row["HasActiveProgram"]) : false
            };
        }
    }
}
