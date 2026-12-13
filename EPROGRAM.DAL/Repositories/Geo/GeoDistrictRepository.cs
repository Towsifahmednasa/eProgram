using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Geo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Geo
{
    public class GeoDistrictRepository
    {
        // ===================== GET ALL =====================
        public List<GeoDistrictDao> GetAll()
        {
            var list = new List<GeoDistrictDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Geo_District_GetAll");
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

        // ===================== GET BY ID =====================
        public GeoDistrictDao? GetById(int districtId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DistrictId", districtId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_District_GetById", param);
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
        // ===================== DIVISION DDL (FROM GeoDistrictRepository) =====================
        public List<GeoDivisionDao> GetDivisionDropdown()
        {
            var list = new List<GeoDivisionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Geo_Division_Get_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapDivisionDropdownRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private GeoDivisionDao MapDivisionDropdownRow(DataRow row)
        {
            return new GeoDivisionDao
            {
                DivisionId = row.Table.Columns.Contains("DivisionId")
                    ? Convert.ToInt32(row["DivisionId"])
                    : 0,

                DivisionName = row.Table.Columns.Contains("DivisionName")
                    ? Convert.ToString(row["DivisionName"]) ?? ""
                    : "",

                IsActive = row.Table.Columns.Contains("IsActive")
                    ? Convert.ToBoolean(row["IsActive"])
                    : true
            };
        }

        /// <summary>
        /// 🔹 For dropdown: all districts under a geo division.
        /// </summary>
        public List<GeoDistrictDao> GetByDivision(int divisionId)
        {
            var list = new List<GeoDistrictDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId", divisionId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_District_GetByDivision", param);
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

        // ===================== INSERT =====================
        public int Insert(GeoDistrictDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId",   entity.DivisionId),
                    new SqlParameter("@DistrictName", entity.DistrictName),
                    new SqlParameter("@IsActive",     entity.IsActive),
                    new SqlParameter("@EntryBy",     (object?)entity.EntryBy ?? DBNull.Value)
                };

                int id = db.SaveDataReturnPrimaryKey("sp_Geo_District_Insert", param);
                db.SqlConnectionClose();
                return id;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ===================== UPDATE =====================
        public bool Update(GeoDistrictDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DistrictId",   entity.DistrictId),
                    new SqlParameter("@DivisionId",   entity.DivisionId),
                    new SqlParameter("@DistrictName", entity.DistrictName),
                    new SqlParameter("@IsActive",     entity.IsActive),
                    new SqlParameter("@UpdateBy",    (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_Geo_District_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ===================== SOFT DELETE =====================
        public bool SoftDelete(int districtId, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DistrictId", districtId),
                    new SqlParameter("@UpdateBy",  userId)
                };

                bool ok = db.UpdateData("sp_Geo_District_SoftDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ===================== DUPLICATE NAME CHECK =====================
        /// <summary>
        /// Checks if a geo district name already exists under a given division,
        /// excluding a specific DistrictId (excludeId).
        /// </summary>
        public bool IsNameExists(int divisionId, string districtName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId",        divisionId),
                    new SqlParameter("@DistrictName",     (object?)districtName ?? DBNull.Value),
                    new SqlParameter("@ExcludeDistrictId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_District_IsNameExists", param);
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
        public bool HasActiveByDivision(int divisionId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
        {
            new SqlParameter("@DivisionId", divisionId)
        };

                DataTable? dt = db.GetDataTable("sp_Geo_District_CountActiveByDivision", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int count = Convert.ToInt32(dt.Rows[0]["ActiveCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ===================== MAP ROW =====================
        private GeoDistrictDao MapRow(DataRow row)
        {
            return new GeoDistrictDao
            {
                DistrictId = row.Field<int>("DistrictId"),
                DivisionId = row.Field<int>("DivisionId"),
                DivisionName = row.Table.Columns.Contains("DivisionName")
                               ? row.Field<string>("DivisionName") ?? ""
                               : "",
                DistrictName = row.Field<string>("DistrictName") ?? "",
                IsActive = row.Field<bool>("IsActive"),

                // যদি parent division এর status কখনো join করে পাঠাও:
                DivisionIsActive = row.Table.Columns.Contains("DivisionIsActive")
                                   ? row.Field<bool>("DivisionIsActive")
                                   : true,

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row.Table.Columns.Contains("EntryDateTime") ? row.Field<DateTime>("EntryDateTime") : DateTime.MinValue,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null,
                IsMigrateData = row.Table.Columns.Contains("IsMigrateData")
                                 ? row.Field<bool?>("IsMigrateData")
                                 : null,
                HasChildThana = row.Table.Columns.Contains("HasChildThana")
    ? Convert.ToBoolean(row["HasChildThana"])
    : false,

                HasActiveThana = row.Table.Columns.Contains("HasActiveThana")
    ? Convert.ToBoolean(row["HasActiveThana"])
    : false,
            };
        }
    }
}
