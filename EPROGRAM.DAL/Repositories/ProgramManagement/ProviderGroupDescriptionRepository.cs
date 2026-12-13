using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProviderGroupDescriptionRepository
    {
        public List<ProviderGroupDescriptionDao> GetAll(bool onlyActive)
        {
            var list = new List<ProviderGroupDescriptionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroupDescription_GetAll", param);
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

        public List<ProviderGroupDescriptionDao> GetDropdown()
        {
            var list = new List<ProviderGroupDescriptionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroupDescription_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapDropdownRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public ProviderGroupDescriptionDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderGroupDescriptionId", id)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroupDescription_GetById", param);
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

        public int Insert(ProviderGroupDescriptionDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderGroupDescriptionName", entity.ProviderGroupDescriptionName),
                    new SqlParameter("@ShortName", entity.ShortName),
                    new SqlParameter("@GroupType", (object?)entity.GroupType ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value),
                    new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                db.SaveData("sp_PM_ProviderGroupDescription_Insert", p);
                db.SqlConnectionClose();

                return Convert.ToInt32(p[p.Count - 1].Value);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(ProviderGroupDescriptionDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderGroupDescriptionId", entity.ProviderGroupDescriptionId),
                    new SqlParameter("@ProviderGroupDescriptionName", entity.ProviderGroupDescriptionName),
                    new SqlParameter("@ShortName", entity.ShortName),
                    new SqlParameter("@DescriptionCode", (object?)entity.DescriptionCode ?? DBNull.Value),
                    new SqlParameter("@GroupType", (object?)entity.GroupType ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_PM_ProviderGroupDescription_Update", p);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(string name, int currentId)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderGroupDescriptionName", (object?)name ?? DBNull.Value),
                    new SqlParameter("@ProviderGroupDescriptionId", currentId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroupDescription_IsNameExists", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return Convert.ToInt32(dt.Rows[0]["Exists"]) > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsShortNameExists(string shortName, int currentId)
        {
            if (string.IsNullOrWhiteSpace(shortName)) return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@ShortName", (object?)shortName ?? DBNull.Value),
                    new SqlParameter("@ProviderGroupDescriptionId", currentId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroupDescription_IsShortNameExists", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return Convert.ToInt32(dt.Rows[0]["Exists"]) > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsCodeExists(string? code, int currentId)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@DescriptionCode", (object?)code ?? DBNull.Value),
                    new SqlParameter("@ProviderGroupDescriptionId", currentId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroupDescription_IsCodeExists", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return Convert.ToInt32(dt.Rows[0]["Exists"]) > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool HasActiveProgram(int providerGroupDescriptionId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderGroupDescriptionId", providerGroupDescriptionId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProviderGroupDescription_HasActiveProgram", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return Convert.ToInt32(dt.Rows[0]["ExistsCount"]) > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ProviderGroupDescriptionDao MapDropdownRow(DataRow row)
        {
            return new ProviderGroupDescriptionDao
            {
                ProviderGroupDescriptionId = row.Field<int>("ProviderGroupDescriptionId"),
                ProviderGroupDescriptionName = row.Field<string>("ProviderGroupDescriptionName") ?? ""
            };
        }

        private ProviderGroupDescriptionDao MapRow(DataRow row)
        {
            return new ProviderGroupDescriptionDao
            {
                ProviderGroupDescriptionId = row.Field<int>("ProviderGroupDescriptionId"),
                ProviderGroupDescriptionName = row.Field<string>("ProviderGroupDescriptionName") ?? "",
                ShortName = row.Field<string>("ShortName") ?? "",
                DescriptionCode = row.Table.Columns.Contains("DescriptionCode") ? row.Field<string?>("DescriptionCode") : null,
                GroupType = row.Table.Columns.Contains("GroupType") ? row.Field<string?>("GroupType") : null,
                IsActive = row.Field<bool>("IsActive"),

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") ? row.Field<DateTime>("EntryDate") : DateTime.MinValue,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null,

                HasProgram = row.Table.Columns.Contains("HasProgram") ? Convert.ToInt32(row["HasProgram"]) == 1 : false,
                HasActiveProgram = row.Table.Columns.Contains("HasActiveProgram") ? Convert.ToInt32(row["HasActiveProgram"]) == 1 : false
            };
        }
    }
}
