using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Office;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Office
{
    public class AreaOfficeRepository
    {
        public bool HasDistrictThanaMapping(int areaOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", areaOfficeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Area_HasDistrictThanaMapping", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                int count = Convert.ToInt32(dt.Rows[0]["TotalCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool HasActiveUser(int areaOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", areaOfficeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Area_HasActiveUser", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                int count = Convert.ToInt32(dt.Rows[0]["ActiveUserCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsRegionalUnderDivisional(int regionalOfficeId, int divisionalOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", regionalOfficeId),
                    new SqlParameter("@DivisionalOfficeId", divisionalOfficeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Regional_IsUnderDivisional", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                int ok = Convert.ToInt32(dt.Rows[0]["IsValid"]);
                return ok == 1;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<AreaOfficeDao> GetAll()
        {
            var list = new List<AreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Office_Area_GetAll");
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

        public List<AreaOfficeDao> GetDropdown()
        {
            var list = new List<AreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Office_Area_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AreaOfficeDao
                    {
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") && row["AreaOfficeId"] != DBNull.Value
                            ? Convert.ToInt32(row["AreaOfficeId"])
                            : 0,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
                            : string.Empty,
                        IsActive = true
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

        public AreaOfficeDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", id)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Area_GetById", param);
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

        public List<AreaOfficeDao> GetByRegional(int regionalOfficeId)
        {
            var list = new List<AreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", regionalOfficeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Area_GetByRegional", param);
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

        public int Insert(AreaOfficeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", entity.RegionalOfficeId),
                    new SqlParameter("@AreaOfficeName", entity.AreaOfficeName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
                };

                int id = db.SaveDataReturnPrimaryKey("sp_Office_Area_Insert", param);
                db.SqlConnectionClose();
                return id;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(AreaOfficeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", entity.AreaOfficeId),
                    new SqlParameter("@RegionalOfficeId", entity.RegionalOfficeId),
                    new SqlParameter("@AreaOfficeName", entity.AreaOfficeName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_Office_Area_Update", param);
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
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", id),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData("sp_Office_Area_SoftDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExistsGlobal(string areaOfficeName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
        {
            new SqlParameter("@AreaOfficeName", (object?)(areaOfficeName?.Trim()) ?? DBNull.Value),
            new SqlParameter("@ExcludeId", excludeId)
        };

                DataTable? dt = db.GetDataTable("sp_Office_Area_IsNameExistsGlobal", param);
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


        public bool IsNameExists(int regionalOfficeId, string areaOfficeName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", regionalOfficeId),
                    new SqlParameter("@AreaOfficeName", (object?)areaOfficeName ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Area_IsNameExists", param);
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
        public bool HasAnyByRegional(int regionalOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
        {
            new SqlParameter("@RegionalOfficeId", regionalOfficeId)
        };

                DataTable? dt = db.GetDataTable("sp_Office_Area_CountByRegional", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                int count = Convert.ToInt32(dt.Rows[0]["TotalCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }


        public bool HasActiveByRegional(int regionalOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
        {
            new SqlParameter("@RegionalOfficeId", regionalOfficeId)
        };

                DataTable? dt = db.GetDataTable("sp_Office_Area_CountActiveByRegional", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                int count = Convert.ToInt32(dt.Rows[0]["ActiveCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }


        private AreaOfficeDao MapRow(DataRow row)
        {
            bool GetBool(string col, bool def = false)
                => row.Table.Columns.Contains(col) ? Convert.ToBoolean(row[col]) : def;

            int GetInt(string col, int def = 0)
                => row.Table.Columns.Contains(col) ? Convert.ToInt32(row[col]) : def;

            string GetStr(string col)
                => row.Table.Columns.Contains(col) ? row[col]?.ToString() ?? "" : "";

            return new AreaOfficeDao
            {
                AreaOfficeId = GetInt("AreaOfficeId"),
                RegionalOfficeId = GetInt("RegionalOfficeId"),
                DivisionalOfficeId = GetInt("DivisionalOfficeId"),

                DivisionalOfficeName = GetStr("DivisionalOfficeName"),
                RegionalOfficeName = GetStr("RegionalOfficeName"),
                AreaOfficeName = GetStr("AreaOfficeName"),

                IsActive = GetBool("IsActive"),

                // ✅ NEW FLAGS
                DivisionalIsActive = GetBool("DivisionalIsActive", true),
                RegionalIsActive = GetBool("RegionalIsActive", true),
                HasDistrictThanaMapping = GetBool("HasDistrictThanaMapping", false),
                HasActiveUser = GetBool("HasActiveUser", false),

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row.Field<DateTime>("EntryDateTime"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null
            };
        }

    }
}
