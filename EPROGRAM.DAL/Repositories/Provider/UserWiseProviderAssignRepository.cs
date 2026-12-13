using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.Office;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class UserWiseProviderAssignRepository
    {
        public int SaveWithDetails(UserWiseProviderAssignMasterDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.UserWiseProviderAssignMasterId == 0;
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.UserWiseProviderAssignMasterId = Insert(model, db);
                    if (model.UserWiseProviderAssignMasterId <= 0)
                        throw new InvalidOperationException("Failed to create user provider assignment.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = Update(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                bool detailOk = SaveDetailsByMaster(
                    model.UserWiseProviderAssignMasterId,
                    model.ProgramId,
                    model.Providers,
                    db);

                if (!detailOk)
                    throw new InvalidOperationException("Failed to save providers.");

                db.SqlConnectionClose();
                return model.UserWiseProviderAssignMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<UserWiseProviderAssignMasterDao> GetAll(
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            DateTime? fromDate,
            DateTime? toDate,
            int? loginUserId)
        {
            var list = new List<UserWiseProviderAssignMasterDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignMaster_GetAll", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapMasterRow(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }
        public UserWiseProviderAssignMasterDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserWiseProviderAssignMasterId", id)
                };

                DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignMaster_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapMasterRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public UserWiseProviderAssignMasterDao? GetByUserId(int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignMaster_GetByUserId", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapMasterRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(UserWiseProviderAssignMasterDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = Insert(entity, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }
        public int Insert(UserWiseProviderAssignMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
    {
        new SqlParameter("@UserId", entity.UserId),
        new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
    };

            DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignMaster_Insert", param);

            if (dt == null || dt.Rows.Count == 0)
                return 0;

            // SP returns: SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
            return Convert.ToInt32(dt.Rows[0]["NewId"]);
        }


        //public int Insert(UserWiseProviderAssignMasterDao entity, DataAccessManager db)
        //{
        //    var param = new List<SqlParameter>
        //    {
        //        new SqlParameter("@UserId", entity.UserId),
        //        new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
        //    };

        //    return db.SaveDataReturnPrimaryKey("sp_UserWiseProviderAssignMaster_Insert", param);
        //}

        public bool Update(UserWiseProviderAssignMasterDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = Update(entity, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(UserWiseProviderAssignMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@UserWiseProviderAssignMasterId", entity.UserWiseProviderAssignMasterId),
                new SqlParameter("@UserId", entity.UserId),
                new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_UserWiseProviderAssignMaster_Update", param);
        }

        public bool Delete(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserWiseProviderAssignMasterId", id)
                };

                bool ok = db.DeleteData("sp_UserWiseProviderAssignMaster_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<UserWiseProviderAssignDetailDao> GetDetailsByMaster(int masterId, int? thanaId = null, int? districtId = null, int? programId = null)
        {
            var list = new List<UserWiseProviderAssignDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserWiseProviderAssignMasterId", masterId),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignDetail_GetByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapDetailRow(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SaveDetailsByMaster(int masterId, int programId, IEnumerable<UserWiseProviderAssignDetailDao> providers, DataAccessManager db)
        {
            var list = (providers ?? Enumerable.Empty<UserWiseProviderAssignDetailDao>())
                .Where(x => x.ProviderId > 0)
                .Select(x => new
                {
                    ProviderId = x.ProviderId,
                    ProgramId = (x.ProgramId.HasValue && x.ProgramId.Value > 0) ? x.ProgramId.Value : (programId > 0 ? programId : 0)
                })
                .Distinct()
                .ToList();

            if (list.Count == 0)
                return false;

            string json = System.Text.Json.JsonSerializer.Serialize(list);

            var param = new List<SqlParameter>
            {
                new SqlParameter("@UserWiseProviderAssignMasterId", masterId),
                new SqlParameter("@ProviderIdsCsv", (object)DBNull.Value),
                new SqlParameter("@ProgramId", programId > 0 ? programId : (object)DBNull.Value),
                new SqlParameter("@ProvidersJson", json)
            };

            return db.UpdateData("sp_UserWiseProviderAssignDetail_SaveByMaster", param);
        }

        public List<UserWiseProviderAssignedProviderDao> GetProviderAssignments(
            IEnumerable<int>? providerIds = null,
            int? userId = null,
            int? programId = null,
            int? excludeMasterId = null)
        {
            var list = new List<UserWiseProviderAssignedProviderDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                string? csv = null;
                if (providerIds != null)
                {
                    var ids = providerIds
                        .Where(id => id > 0)
                        .Distinct()
                        .ToList();

                    if (ids.Count > 0)
                        csv = string.Join(",", ids);
                }

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderIdsCsv", (object?)csv ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignDetail_ForUser", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new UserWiseProviderAssignedProviderDao
                    {
                        ProviderId = row.Table.Columns.Contains("ProviderId")
                            ? row.Field<int>("ProviderId")
                            : 0,
                        UserId = row.Table.Columns.Contains("UserId")
                            ? row.Field<int>("UserId")
                            : 0,
                        UserWiseProviderAssignMasterId = row.Table.Columns.Contains("UserWiseProviderAssignMasterId")
                            ? row.Field<int>("UserWiseProviderAssignMasterId")
                            : 0
                    });
                }

                if (excludeMasterId.HasValue && excludeMasterId.Value > 0)
                {
                    list = list
                        .Where(x => x.UserWiseProviderAssignMasterId != excludeMasterId.Value)
                        .ToList();
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public UserWiseProviderAssignedProviderDao? GetProviderAssignmentConflict(
            int providerId,
            int programId,
            int? excludeUserId = null,
            int? excludeMasterId = null)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderId", providerId),
                    new SqlParameter("@ProgramId", programId),
                    new SqlParameter("@ExcludeUserId", (object?)excludeUserId ?? DBNull.Value),
                    new SqlParameter("@ExcludeMasterId", (object?)excludeMasterId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignDetail_CheckConflict", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                var row = dt.Rows[0];
                return new UserWiseProviderAssignedProviderDao
                {
                    ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int>("ProviderId") : providerId,
                    UserId = row.Table.Columns.Contains("UserId") ? row.Field<int>("UserId") : 0,
                    UserWiseProviderAssignMasterId = row.Table.Columns.Contains("UserWiseProviderAssignMasterId")
                        ? row.Field<int>("UserWiseProviderAssignMasterId")
                        : 0,
                    UserName = row.Table.Columns.Contains("UserName")
                        ? row.Field<string>("UserName") ?? string.Empty
                        : string.Empty
                };
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<UserWiseProviderAssignedProviderDao> GetProviderAssignmentConflicts(
            IEnumerable<int> providerIds,
            int programId,
            int? excludeUserId = null,
            int? excludeMasterId = null)
        {
            var ids = (providerIds ?? Enumerable.Empty<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (ids.Count == 0) return new List<UserWiseProviderAssignedProviderDao>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderIdsCsv", string.Join(",", ids)),
                    new SqlParameter("@ProgramId", programId),
                    new SqlParameter("@ExcludeUserId", (object?)excludeUserId ?? DBNull.Value),
                    new SqlParameter("@ExcludeMasterId", (object?)excludeMasterId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_UserWiseProviderAssignDetail_CheckConflictList", param);
                db.SqlConnectionClose();

                var list = new List<UserWiseProviderAssignedProviderDao>();
                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new UserWiseProviderAssignedProviderDao
                    {
                        ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int>("ProviderId") : 0,
                        UserId = row.Table.Columns.Contains("UserId") ? row.Field<int>("UserId") : 0,
                        UserWiseProviderAssignMasterId = row.Table.Columns.Contains("UserWiseProviderAssignMasterId")
                            ? row.Field<int>("UserWiseProviderAssignMasterId")
                            : 0,
                        UserName = row.Table.Columns.Contains("UserName")
                            ? row.Field<string>("UserName") ?? string.Empty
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

        public List<ProgramDDLDao> GetProgramsByUserId(int userId)
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dtIds = db.GetDataTable("sp_UserProgramDetail_GetByUserId", param);
                if (dtIds == null)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var programIds = new HashSet<int>();
                foreach (DataRow row in dtIds.Rows)
                {
                    if (row.Table.Columns.Contains("ProgramId"))
                        programIds.Add(row.Field<int>("ProgramId"));
                }

                if (programIds.Count == 0)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var paramAll = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", true)
                };

                DataTable? dtAll = db.GetDataTable("sp_PM_Program_DDL", paramAll);
                db.SqlConnectionClose();

                if (dtAll == null) return list;

                foreach (DataRow row in dtAll.Rows)
                {
                    if (!row.Table.Columns.Contains("ProgramId")) continue;
                    int id = row.Field<int>("ProgramId");
                    if (!programIds.Contains(id)) continue;

                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = id,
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

        public List<ProgramDDLDao> GetProgramDDL(int? loginUserId)
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_PM_UserWiseProgram_DDL", param);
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

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            return GetProgramWiseUserDropdown(programId, areaOfficeId, null);
        }

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_GetProgramWiseUserDropdown", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = row.Table.Columns.Contains("UserId") && row["UserId"] != DBNull.Value
                            ? Convert.ToInt32(row["UserId"])
                            : 0,
                        UserName = row.Table.Columns.Contains("UserName") && row["UserName"] != DBNull.Value
                            ? Convert.ToString(row["UserName"]) ?? string.Empty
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

        public List<AreaOfficeDao> GetAreaOfficesByUserId(int userId)
        {
            var list = new List<AreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dtUser = db.GetDataTable("sp_Auth_User_GetById", param);
                if (dtUser == null || dtUser.Rows.Count == 0)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var row = dtUser.Rows[0];
                int areaOfficeId = row.Table.Columns.Contains("AreaOfficeId")
                    ? (row.Field<int?>("AreaOfficeId") ?? 0)
                    : 0;

                if (areaOfficeId <= 0)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var paramArea = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", areaOfficeId)
                };

                DataTable? dtArea = db.GetDataTable("sp_Office_Area_GetById", paramArea);
                db.SqlConnectionClose();

                if (dtArea == null || dtArea.Rows.Count == 0) return list;

                var areaRow = dtArea.Rows[0];
                list.Add(new AreaOfficeDao
                {
                    AreaOfficeId = areaOfficeId,
                    AreaOfficeName = areaRow.Table.Columns.Contains("AreaOfficeName")
                        ? (areaRow.Field<string>("AreaOfficeName") ?? string.Empty)
                        : string.Empty
                });

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private UserWiseProviderAssignMasterDao MapMasterRow(DataRow row)
        {
            return new UserWiseProviderAssignMasterDao
            {
                UserWiseProviderAssignMasterId = row.Table.Columns.Contains("UserWiseProviderAssignMasterId")
                    ? row.Field<int>("UserWiseProviderAssignMasterId")
                    : 0,
                UserId = row.Table.Columns.Contains("UserId")
                    ? row.Field<int>("UserId")
                    : 0,
                ProgramId = row.Table.Columns.Contains("ProgramId")
                    ? (row.Field<int?>("ProgramId") ?? 0)
                    : 0,
                UserCode = row.Table.Columns.Contains("UserCode")
                    ? row.Field<string>("UserCode") ?? string.Empty
                    : string.Empty,
                UserName = row.Table.Columns.Contains("UserName")
                    ? row.Field<string>("UserName") ?? string.Empty
                    : string.Empty,
                AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                    ? row.Field<string>("AreaOfficeName") ?? string.Empty
                    : string.Empty,
                DivisionId = row.Table.Columns.Contains("DivisionId")
                    ? row.Field<int?>("DivisionId")
                    : null,
                DivisionName = row.Table.Columns.Contains("DivisionName")
                    ? row.Field<string>("DivisionName") ?? string.Empty
                    : string.Empty,
                DistrictId = row.Table.Columns.Contains("DistrictId")
                    ? row.Field<int?>("DistrictId")
                    : null,
                DistrictName = row.Table.Columns.Contains("DistrictName")
                    ? row.Field<string>("DistrictName") ?? string.Empty
                    : string.Empty,
                ThanaId = row.Table.Columns.Contains("ThanaId")
                    ? row.Field<int?>("ThanaId")
                    : null,
                ThanaName = row.Table.Columns.Contains("ThanaName")
                    ? row.Field<string>("ThanaName") ?? string.Empty
                    : string.Empty,
                EntryBy = row.Table.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,
                EntryDateTime = row.Table.Columns.Contains("EntryDateTime")
                    ? row.Field<DateTime?>("EntryDateTime")
                    : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime")
                    ? row.Field<DateTime?>("UpdateDateTime")
                    : null,
                ProviderCount = row.Table.Columns.Contains("ProviderCount")
                    ? row.Field<int>("ProviderCount")
                    : 0
            };
        }

        private UserWiseProviderAssignDetailDao MapDetailRow(DataRow row)
        {
            return new UserWiseProviderAssignDetailDao
            {
                UserWiseProviderAssignDetailId = GetInt(row, "UserWiseProviderAssignDetailId"),
                UserWiseProviderAssignMasterId = GetInt(row, "UserWiseProviderAssignMasterId"),
                ProviderId = GetInt(row, "ProviderId"),
                ProgramId = GetNullableInt(row, "ProgramId"),
                ProgramName = GetString(row, "ProgramName"),
                DistrictId = GetNullableInt(row, "DistrictId"),
                DistrictName = GetString(row, "DistrictName"),
                ThanaId = GetNullableInt(row, "ThanaId"),
                ThanaName = GetString(row, "ThanaName"),
                ProviderCode = GetString(row, "ProviderCode"),
                ProviderName = GetString(row, "ProviderName"),
                MobileNo = GetString(row, "MobileNo"),
                PresentAddress = GetString(row, "PresentAddress"),
                WardOrMarket = GetString(row, "WardOrMarket"),
                Outlet = GetString(row, "Outlet")
            };
        }

        private static int GetInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return 0;

            return Convert.ToInt32(row[columnName]);
        }

        private static int? GetNullableInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return null;

            return Convert.ToInt32(row[columnName]);
        }

        private static string? GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return null;

            return Convert.ToString(row[columnName]);
        }
    }
}
