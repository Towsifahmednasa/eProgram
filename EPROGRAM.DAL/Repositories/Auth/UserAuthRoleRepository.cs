using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Auth
{
    public class UserAuthRoleRepository
    {
        public List<UserAuthRoleDao> GetAll()
        {
            var list = new List<UserAuthRoleDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Auth_Role_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRow(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public UserAuthRoleDao? GetById(int roleId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RoleId", roleId)
                };

                DataTable? dt = db.GetDataTable("sp_Auth_Role_GetById", param);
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

        public int Insert(UserAuthRoleDao entity, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RoleName", entity.RoleName),
                    new SqlParameter("@IsSystem", false),
                    new SqlParameter("@IsActive", true),
                    new SqlParameter("@EntryBy", currentUserId)
                };

                int newId = db.SaveDataReturnPrimaryKey("sp_Auth_Role_Insert", param);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(UserAuthRoleDao entity, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RoleId", entity.RoleId),
                    new SqlParameter("@RoleName", entity.RoleName),
                    new SqlParameter("@UpdateBy", currentUserId)
                };

                bool ok = db.UpdateData("sp_Auth_Role_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsRoleNameExists(string roleName, int excludeRoleId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RoleName", (object?)roleName ?? DBNull.Value),
                    new SqlParameter("@ExcludeRoleId", excludeRoleId)
                };

                DataTable? dt = db.GetDataTable("sp_Auth_Role_IsNameExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int exists = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return exists > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static UserAuthRoleDao MapRow(DataRow row)
        {
            return new UserAuthRoleDao
            {
                RoleId = row.Field<int>("RoleId"),
                RoleCode = row.Field<string>("RoleCode") ?? string.Empty,
                RoleName = row.Field<string>("RoleName") ?? string.Empty,
                Description = row.Table.Columns.Contains("Description") ? row.Field<string?>("Description") : null,
                IsSystem = row.Table.Columns.Contains("IsSystem") && row.Field<bool>("IsSystem"),
                IsActive = row.Table.Columns.Contains("IsActive") && row.Field<bool>("IsActive"),
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") ? row.Field<DateTime>("EntryDate") : DateTime.MinValue,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null
            };
        }
    }
}
