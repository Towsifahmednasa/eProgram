using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.Auth
{
    public class AuthUserRepository
    {
        // ===================== LOGIN =====================

        /// <summary>
        /// Login by LoginName + PasswordPlain.
        /// NOTE: SP should handle the password verification.
        /// We DO NOT return password back to the caller.
        /// </summary>
        public AuthUserDao? GetByLogin(string loginName, string passwordPlain)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@LoginName",     (object?)loginName     ?? DBNull.Value),
                    new SqlParameter("@PasswordPlain", (object?)passwordPlain ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Auth_User_GetByLogin", parameters);

                db.SqlConnectionClose();   // ✅ commit/close

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true); // ✅ rollback on error
                throw;
            }
        }

        public void UpdateLastLogin(int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                db.SaveData("sp_Auth_User_UpdateLastLogin", parameters);

                db.SqlConnectionClose();   // ✅ commit/close
            }
            catch
            {
                db.SqlConnectionClose(true); // ✅ rollback
                throw;
            }
        }

        // ===================== CRUD FOR SERVICE =====================

        /// <summary>
        /// Lightweight lookup for employee dropdown (active only).
        /// </summary>
        public List<AuthUserDao> GetEmployeeDropdown()
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable2("sp_Auth_User_GetEmployeeDropdown", null);

                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = row.Field<int>("UserId"),
                        UserName = row.Field<string>("UserName") ?? string.Empty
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
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", true)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Program_DDL", param);

                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int>("ProgramId") : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName")
                            ? (row.Field<string>("ProgramName") ?? string.Empty)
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

        public List<ProgramDDLDao> GetProgramDDLforReport(int? loginUserId)
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", true),
                    new SqlParameter("@UserId", loginUserId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Program_DDL_ForReport", param);

                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int>("ProgramId") : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName")
                            ? (row.Field<string>("ProgramName") ?? string.Empty)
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


        public List<AuthRoleDao> GetUserRoleDDL()
        {
            var list = new List<AuthRoleDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable2("sp_Auth_Role_DDL", null);

                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthRoleDao
                    {
                        RoleId = row.Table.Columns.Contains("RoleId") ? row.Field<int>("RoleId") : 0,
                        RoleName = row.Table.Columns.Contains("RoleName")
                            ? (row.Field<string>("RoleName") ?? string.Empty)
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

        public List<int> GetActiveProgramIds(int userId)
        {
            var list = new List<int>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dt = db.GetDataTable("sp_UserProgramDetail_GetByUserId", param);

                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    if (row.Table.Columns.Contains("ProgramId"))
                        list.Add(row.Field<int>("ProgramId"));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void SaveProgramDetails(int userId, List<int> programIds)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                SaveProgramDetails(userId, programIds, db);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void SaveProgramDetails(int userId, List<int> programIds, DataAccessManager db)
        {
            var idsCsv = string.Join(",", programIds ?? new List<int>());
            var param = new List<SqlParameter>
            {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@ProgramIds", (object?)idsCsv ?? DBNull.Value)
            };

            db.SaveData("sp_UserProgramDetail_SaveList", param);
        }

        public List<AuthUserDao> GetAll(
            int? areaOfficeId = null,
            int? regionalOfficeId = null,
            int? divisionalOfficeId = null,
            bool? activeStatus = null,
            int? programId = null)
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@ActiveStatus", (object?)activeStatus ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Auth_User_GetAll", parameters);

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

        public AuthUserDao? GetById(int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dt = db.GetDataTable("sp_Auth_User_GetById", parameters);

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

        /// <summary>
        /// Insert new user. Password must come as hashed string.
        /// Only the parameters you actually send will be written;
        /// other DB columns will take default/null from SP/table.
        /// </summary>
        public int Insert(AuthUserDao entity, string passwordHash)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = Insert(entity, passwordHash, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(AuthUserDao entity, string passwordHash, DataAccessManager db)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@UserCode",       (object?)entity.UserCode       ?? DBNull.Value),
                new SqlParameter("@UserName",       (object?)entity.UserName       ?? DBNull.Value),
                new SqlParameter("@LoginName",      (object?)entity.LoginName      ?? DBNull.Value),
                new SqlParameter("@PasswordHash",   (object?)entity.PasswordHash          ?? DBNull.Value),
                new SqlParameter("@Email",          (object?)entity.Email          ?? DBNull.Value),
                new SqlParameter("@MobileNo",       (object?)entity.MobileNo       ?? DBNull.Value),
                new SqlParameter("@IsActive",       entity.IsActive),
                new SqlParameter("@IsWebUser",      entity.IsWebUser),
                new SqlParameter("@IsAppsUser",     entity.IsAppsUser),
                new SqlParameter("@IsSuperAdmin", entity.IsSuperAdmin),
                new SqlParameter("@DefaultProjectId",
                    (object?)entity.DefaultProjectId ?? DBNull.Value),
                new SqlParameter("@UserRoleId",
                    (object?)entity.UserRoleId ?? DBNull.Value),
                new SqlParameter("@IsMainDashboard",  entity.IsMainDashboard),
                new SqlParameter("@IsDepotDashboard", entity.IsDepotDashboard),
                new SqlParameter("@IsExpProduct",     entity.IsExpProduct),
                new SqlParameter("@EntryBy",
                    (object?)entity.EntryBy ?? DBNull.Value),

                // ===== New fields for User Entry (Insert) =====

                new SqlParameter("@DesignationId",
                    (object?)entity.DesignationId ?? DBNull.Value),
                new SqlParameter("@SupervisorId",
                    (object?)entity.SupervisorId ?? DBNull.Value),
                //new SqlParameter("@DivisionId",
                //    (object?)entity.DivisionId ?? DBNull.Value),
                //new SqlParameter("@RegionId",
                //    (object?)entity.RegionId ?? DBNull.Value),
                new SqlParameter("@AreaOfficeId",
                    (object?)entity.AreaOfficeId ?? DBNull.Value),
                new SqlParameter("@AreaOfficeIds",
                    string.IsNullOrWhiteSpace(entity.AreaOfficeIds) ? DBNull.Value : (object)entity.AreaOfficeIds),
                new SqlParameter("@IMEI_One",
                    string.IsNullOrWhiteSpace(entity.IMEI_One) ? DBNull.Value : (object)entity.IMEI_One),
                new SqlParameter("@IMEI_Two",
                    string.IsNullOrWhiteSpace(entity.IMEI_Two) ? DBNull.Value : (object)entity.IMEI_Two)
            };

            int newId = db.SaveDataReturnPrimaryKey("sp_Auth_User_Insert", parameters);
            return newId;
        }

        /// <summary>
        /// Update user. If passwordHash is null, SP should keep existing password.
        /// </summary>
        public bool Update(AuthUserDao entity, string? passwordHash)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = Update(entity, passwordHash, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(AuthUserDao entity, string? passwordHash, DataAccessManager db)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@UserId",         entity.UserId),
                new SqlParameter("@UserCode",       (object?)entity.UserCode       ?? DBNull.Value),
                new SqlParameter("@UserName",       (object?)entity.UserName       ?? DBNull.Value),
                new SqlParameter("@LoginName",      (object?)entity.LoginName      ?? DBNull.Value),
                new SqlParameter("@PasswordHash",
                    (object?)entity.PasswordHash ?? DBNull.Value),
                new SqlParameter("@Email",          (object?)entity.Email          ?? DBNull.Value),
                new SqlParameter("@MobileNo",       (object?)entity.MobileNo       ?? DBNull.Value),
                new SqlParameter("@IsActive",       entity.IsActive),
                new SqlParameter("@IsWebUser",      entity.IsWebUser),
                new SqlParameter("@IsAppsUser",     entity.IsAppsUser),
                new SqlParameter("@IsSuperAdmin", entity.IsSuperAdmin),
                new SqlParameter("@DefaultProjectId",
                    (object?)entity.DefaultProjectId ?? DBNull.Value),
                new SqlParameter("@UserRoleId",
                    (object?)entity.UserRoleId ?? DBNull.Value),
                new SqlParameter("@IsMainDashboard",  entity.IsMainDashboard),
                new SqlParameter("@IsDepotDashboard", entity.IsDepotDashboard),
                new SqlParameter("@IsExpProduct",     entity.IsExpProduct),
                new SqlParameter("@UpdateBy",
                    (object?)entity.UpdateBy ?? DBNull.Value),

                // ===== New fields for User Entry (Update) =====

                new SqlParameter("@DesignationId",
                    (object?)entity.DesignationId ?? DBNull.Value),
                new SqlParameter("@SupervisorId",
                    (object?)entity.SupervisorId ?? DBNull.Value),
                new SqlParameter("@AreaOfficeId",
                    (object?)entity.AreaOfficeId ?? DBNull.Value),
                new SqlParameter("@AreaOfficeIds",
                    string.IsNullOrWhiteSpace(entity.AreaOfficeIds) ? DBNull.Value : (object)entity.AreaOfficeIds),
                new SqlParameter("@IMEI_One",
                    string.IsNullOrWhiteSpace(entity.IMEI_One) ? DBNull.Value : (object)entity.IMEI_One),
                new SqlParameter("@IMEI_Two",
                    string.IsNullOrWhiteSpace(entity.IMEI_Two) ? DBNull.Value : (object)entity.IMEI_Two)
            };

            bool ok = db.UpdateData("sp_Auth_User_Update", parameters);
            return ok;
        }

        public bool SoftDelete(int userId, int updateBy)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId",  userId),
                    new SqlParameter("@UpdateBy", updateBy)
                };

                bool ok = db.UpdateData("sp_Auth_User_SoftDelete", parameters);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsLoginNameExists(string loginName, int excludeUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@LoginName", (object?)loginName ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeUserId)
                };

                DataTable? dt = db.GetDataTable("sp_Auth_User_IsLoginNameExists", parameters);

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

        public bool IsMobileNoExists(string mobileNo, int excludeUserId)
        {
            if (string.IsNullOrWhiteSpace(mobileNo))
                return false;

            string target = mobileNo.Trim();
            var users = GetAll();

            foreach (var user in users)
            {
                if (user.UserId == excludeUserId)
                    continue;

                if (string.IsNullOrWhiteSpace(user.MobileNo))
                    continue;

                if (string.Equals(user.MobileNo.Trim(), target, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private static bool GetBooleanValue(DataRow row, string columnName, bool defaultValue = false)
        {
            if (!row.Table.Columns.Contains(columnName))
                return defaultValue;

            object value = row[columnName];
            if (value == null || value == DBNull.Value)
                return defaultValue;

            return Convert.ToBoolean(value);
        }

        // ===================== HELPER MAPPER =====================

        private AuthUserDao MapRow(DataRow row)
        {
            var dt = row.Table;

            var user = new AuthUserDao
            {
                UserId = row.Field<int>("UserId"),

                UserCode = dt.Columns.Contains("UserCode")
                    ? (row["UserCode"] as string ?? string.Empty)
                    : string.Empty,

                UserName = dt.Columns.Contains("UserName")
                    ? (row["UserName"] as string ?? string.Empty)
                    : string.Empty,

                LoginName = dt.Columns.Contains("LoginName")
                    ? (row["LoginName"] as string ?? string.Empty)
                    : string.Empty,

                Email = dt.Columns.Contains("Email")
                    ? (row["Email"] as string ?? string.Empty)
                    : string.Empty,

                MobileNo = dt.Columns.Contains("MobileNo")
                    ? (row["MobileNo"] as string ?? string.Empty)
                    : string.Empty,

                PasswordHash = dt.Columns.Contains("PasswordHash")
                    ? (row["PasswordHash"] as string ?? string.Empty)
                    : string.Empty,

                IsActive = GetBooleanValue(row, "IsActive"),

                ActiveInactiveDate = dt.Columns.Contains("ActiveInactiveDate")
                    ? row.Field<DateTime?>("ActiveInactiveDate")
                    : null,

                IsWebUser = GetBooleanValue(row, "IsWebUser"),

                IsAppsUser = GetBooleanValue(row, "IsAppsUser"),

                IsSuperAdmin = GetBooleanValue(row, "IsSuperAdmin"),

                DefaultProjectId = dt.Columns.Contains("DefaultProjectId")
                    ? row.Field<int?>("DefaultProjectId")
                    : (int?)null,

                UserRoleId = dt.Columns.Contains("UserRoleId")
                    ? row.Field<int?>("UserRoleId")
                    : (int?)null,

                UserTypeId = dt.Columns.Contains("UserTypeId")
                    ? row.Field<int?>("UserTypeId")
                    : (int?)null,

                EmpInfoId = dt.Columns.Contains("EmpInfoId")
                    ? row.Field<int?>("EmpInfoId")
                    : (int?)null,

                CentralWarehouseId = dt.Columns.Contains("CentralWarehouseId")
                    ? row.Field<int?>("CentralWarehouseId")
                    : (int?)null,

                RoleName = dt.Columns.Contains("RoleName")
                    ? row["RoleName"] as string
                    : null,

                DefaultProjectName = dt.Columns.Contains("DefaultProjectName")
                    ? row["DefaultProjectName"] as string
                    : null,

                IsMainDashboard = GetBooleanValue(row, "IsMainDashboard"),

                IsDepotDashboard = GetBooleanValue(row, "IsDepotDashboard"),

                IsExpProduct = GetBooleanValue(row, "IsExpProduct"),

                IMEI_One = dt.Columns.Contains("IMEI_One")
                    ? row["IMEI_One"] as string
                    : null,

                IMEI_Two = dt.Columns.Contains("IMEI_Two")
                    ? row["IMEI_Two"] as string
                    : null,

                DeviceInfo_1 = dt.Columns.Contains("DeviceInfo_1")
                    ? row["DeviceInfo_1"] as string
                    : null,

                DeviceInfo_2 = dt.Columns.Contains("DeviceInfo_2")
                    ? row["DeviceInfo_2"] as string
                    : null,

                OS_1 = dt.Columns.Contains("OS_1")
                    ? row["OS_1"] as string
                    : null,

                OS_2 = dt.Columns.Contains("OS_2")
                    ? row["OS_2"] as string
                    : null,

                OS_Version_1 = dt.Columns.Contains("OS_Version_1")
                    ? row["OS_Version_1"] as string
                    : null,

                OS_Version_2 = dt.Columns.Contains("OS_Version_2")
                    ? row["OS_Version_2"] as string
                    : null,

                LastAccessTime_1 = dt.Columns.Contains("LastAccessTime_1")
                    ? row.Field<DateTime?>("LastAccessTime_1")
                    : null,

                LastAccessTime_2 = dt.Columns.Contains("LastAccessTime_2")
                    ? row.Field<DateTime?>("LastAccessTime_2")
                    : null,

                AppVer_1 = dt.Columns.Contains("AppVer_1")
                    ? row["AppVer_1"] as string
                    : null,

                AppVer_2 = dt.Columns.Contains("AppVer_2")
                    ? row["AppVer_2"] as string
                    : null,

                EntryBy = dt.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,

                EntryDate = dt.Columns.Contains("EntryDate")
                    ? row.Field<DateTime>("EntryDate")
                    : DateTime.MinValue,

                UpdateBy = dt.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,

                UpdateDate = dt.Columns.Contains("UpdateDate")
                    ? row.Field<DateTime?>("UpdateDate")
                    : null,

                LastLoginOn = dt.Columns.Contains("LastLoginOn")
                    ? row.Field<DateTime?>("LastLoginOn")
                    : null,

                // ===== New fields for User Entry / filters =====

                HrUserId = dt.Columns.Contains("HrUserId")
                    ? (row["HrUserId"] as string ?? string.Empty)
                    : (dt.Columns.Contains("UserCode")
                        ? (row["UserCode"] as string ?? string.Empty)
                        : string.Empty),

                DesignationId = dt.Columns.Contains("DesignationId")
                    ? row.Field<int?>("DesignationId")
                    : (int?)null,

                SupervisorId = dt.Columns.Contains("SupervisorId")
                    ? row.Field<int?>("SupervisorId")
                    : (int?)null,

                DivisionId = dt.Columns.Contains("DivisionId")
                    ? row.Field<int?>("DivisionId")
                    : dt.Columns.Contains("DivisionalOfficeId")
                        ? row.Field<int?>("DivisionalOfficeId")
                        : (int?)null,

                RegionId = dt.Columns.Contains("RegionId")
                    ? row.Field<int?>("RegionId")
                    : dt.Columns.Contains("RegionalOfficeId")
                        ? row.Field<int?>("RegionalOfficeId")
                        : (int?)null,

                AreaOfficeId = dt.Columns.Contains("AreaOfficeId")
                    ? row.Field<int?>("AreaOfficeId")
                    : (int?)null,

                AreaOfficeIds = dt.Columns.Contains("AreaOfficeIds")
                    ? (row["AreaOfficeIds"] as string ?? string.Empty)
                    : string.Empty,

                // ===== New *name* columns from sp_Auth_User_GetAll =====

                DesignationName = dt.Columns.Contains("DesignationName")
                    ? (row["DesignationName"] as string ?? string.Empty)
                    : string.Empty,

                DivisionalOfficeName = dt.Columns.Contains("DivisionalOfficeName")
                    ? (row["DivisionalOfficeName"] as string ?? string.Empty)
                    : string.Empty,

                RegionalOfficeName = dt.Columns.Contains("RegionalOfficeName")
                    ? (row["RegionalOfficeName"] as string ?? string.Empty)
                    : string.Empty,

                AreaOfficeName = dt.Columns.Contains("AreaOfficeName")
                    ? (row["AreaOfficeName"] as string ?? string.Empty)
                    : string.Empty,

                SupervisorName = dt.Columns.Contains("SupervisorName")
                    ? (row["SupervisorName"] as string ?? string.Empty)
                    : string.Empty,

                ProgramId = dt.Columns.Contains("ProgramId")
                    ? row.Field<int?>("ProgramId")
                    : null,

                ProgramName = dt.Columns.Contains("ProgramName")
                    ? (row["ProgramName"] as string ?? string.Empty)
                    : string.Empty
            };

            return user;
        }

public bool VerifyCurrentPassword(int userId, string currentPasswordPlain)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dt = db.GetDataTable("sp_Auth_User_GetById", parameters);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                string storedPassword = dt.Columns.Contains("PasswordHash")
                    ? (dt.Rows[0]["PasswordHash"] as string ?? string.Empty)
                    : string.Empty;

                return string.Equals(storedPassword, currentPasswordPlain, StringComparison.Ordinal);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool ChangePassword(int userId, string newPasswordPlain)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@PasswordHash", newPasswordPlain)
                };

                string query = "UPDATE dbo.tbl_Auth_User SET PasswordHash = @PasswordHash, UpdateDate = GETDATE() WHERE UserId = @UserId";
                bool ok = db.UpdateDataByQuery(query, parameters);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }
    }
}
