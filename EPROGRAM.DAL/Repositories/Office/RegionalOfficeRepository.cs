using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.Office.EPROGRAM.DAO.Entities.Office;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Office
{
    public class RegionalOfficeRepository
    {
        public List<RegionalOfficeDao> GetAll()
        {
            var list = new List<RegionalOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Office_Regional_GetAll");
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

       


        public RegionalOfficeDao? GetById(int regionalOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", regionalOfficeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Regional_GetById", param);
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

        public List<RegionalOfficeDao> GetByDivisional(int divisionalOfficeId)
        {
            var list = new List<RegionalOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionalOfficeId", divisionalOfficeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Regional_GetByDivisional", param);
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

        public int Insert(RegionalOfficeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionalOfficeId", entity.DivisionalOfficeId),
                    new SqlParameter("@RegionalOfficeName", entity.RegionalOfficeName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
                };

                int id = db.SaveDataReturnPrimaryKey("sp_Office_Regional_Insert", param);
                db.SqlConnectionClose();
                return id;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(RegionalOfficeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", entity.RegionalOfficeId),
                    new SqlParameter("@DivisionalOfficeId", entity.DivisionalOfficeId),
                    new SqlParameter("@RegionalOfficeName", entity.RegionalOfficeName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_Office_Regional_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SoftDelete(int regionalOfficeId, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", regionalOfficeId),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData("sp_Office_Regional_SoftDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ✅ Optional: Hard delete like divisional
        public bool HardDelete(int regionalOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@RegionalOfficeId", regionalOfficeId)
                };

                bool ok = db.DeleteData("sp_Office_Regional_HardDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(int divisionalOfficeId, string regionalOfficeName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionalOfficeId", divisionalOfficeId),
                    new SqlParameter("@RegionalOfficeName", regionalOfficeName),
                    new SqlParameter("@ExcludeRegionalOfficeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_Office_Regional_IsNameExists", param);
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

        private RegionalOfficeDao MapRow(DataRow row)
        {
            return new RegionalOfficeDao
            {
                RegionalOfficeId = row.Field<int>("RegionalOfficeId"),
                DivisionalOfficeId = row.Field<int>("DivisionalOfficeId"),

                DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName")
                    ? row.Field<string>("DivisionalOfficeName") ?? ""
                    : "",

                RegionalOfficeName = row.Field<string>("RegionalOfficeName") ?? "",
                IsActive = row.Field<bool>("IsActive"),

                DivisionalIsActive = row.Table.Columns.Contains("DivisionalIsActive")
                    ? row.Field<bool>("DivisionalIsActive")
                    : true,

                // ✅ NEW (SP must return these)
                HasAnyArea = row.Table.Columns.Contains("HasAnyArea")
                    ? Convert.ToBoolean(row["HasAnyArea"])
                    : false,

                HasActiveArea = row.Table.Columns.Contains("HasActiveArea")
                    ? Convert.ToBoolean(row["HasActiveArea"])
                    : false,

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row.Table.Columns.Contains("EntryDateTime")
                    ? row.Field<DateTime>("EntryDateTime")
                    : DateTime.MinValue,

                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime")
                    ? row.Field<DateTime?>("UpdateDateTime")
                    : null
            };
        }
    }
}
