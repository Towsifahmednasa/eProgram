using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Geo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Geo
{
    public class GeoThanaRepository
    {
        public bool HasOfficeWiseDistrictThanaMapping(int thanaId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ThanaId", thanaId)
                };

                DataTable? dt = db.GetDataTable("sp_OfficeWiseDistrictThana_CountByThana", param);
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
        // ===================== GET ALL =====================
        public List<GeoThanaDao> GetAll()
        {
            var list = new List<GeoThanaDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Geo_Thana_GetAll");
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

        // ===================== GET DDL =====================
        //public List<GeoThanaDao> GetThanaDDL()
        //{
        //    var list = new List<GeoThanaDao>();
        //    var db = new DataAccessManager();
        //    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

        //    try
        //    {
        //        DataTable? dt = db.GetDataTable("sp_Geo_Thana_DDL");
        //        db.SqlConnectionClose();

        //        if (dt == null) return list;

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            list.Add(MapRow(row));
        //        }

        //        return list;
        //    }
        //    catch
        //    {
        //        db.SqlConnectionClose(true);
        //        throw;
        //    }
        //}
        // ===================== GET Area Office Wise select DDL =====================
        public List<GeoThanaDao> GetByAreaOffice(int areaOfficeId)
        {
            var list = new List<GeoThanaDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaofficeId", areaOfficeId)
                };

                DataTable? dt = db.GetDataTable("sp_AreaOffice_Wise_Thana_DDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapDdlRow(row));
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
        public GeoThanaDao? GetById(int thanaId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ThanaId", thanaId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_Thana_GetById", param);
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
        /// 🔹 For dropdown: all thanas under a district.
        /// </summary>
        public List<GeoThanaDao> GetByDistrict(int districtId)
        {
            var list = new List<GeoThanaDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DistrictId", districtId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_Thana_GetByDistrict", param);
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

        // (optional) যদি দরকার হয়: division অনুযায়ী সব thana
        public List<GeoThanaDao> GetByDivision(int divisionId)
        {
            var list = new List<GeoThanaDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId", divisionId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_Thana_GetByDivision", param);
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
        public int Insert(GeoThanaDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DistrictId",        entity.DistrictId),
                    new SqlParameter("@ThanaName",         entity.ThanaName),
                    new SqlParameter("@IsActive",          entity.IsActive),
                    new SqlParameter("@IsCityCorporation", entity.IsCityCorporation),
                    new SqlParameter("@IsPourosova",       entity.IsPourosova),
                    new SqlParameter("@IsGeneralThana",    entity.IsGeneralThana),
                    new SqlParameter("@EntryBy",          (object?)entity.EntryBy ?? DBNull.Value)
                };

                int id = db.SaveDataReturnPrimaryKey("sp_Geo_Thana_Insert", param);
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
        public bool Update(GeoThanaDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ThanaId",           entity.ThanaId),
                    new SqlParameter("@DistrictId",        entity.DistrictId),
                    new SqlParameter("@ThanaName",         entity.ThanaName),
                    new SqlParameter("@IsActive",          entity.IsActive),
                    new SqlParameter("@IsCityCorporation", entity.IsCityCorporation),
                    new SqlParameter("@IsPourosova",       entity.IsPourosova),
                    new SqlParameter("@IsGeneralThana",    entity.IsGeneralThana),
                    new SqlParameter("@UpdateBy",         (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_Geo_Thana_Update", param);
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
        public bool SoftDelete(int thanaId, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ThanaId", thanaId),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData("sp_Geo_Thana_SoftDelete", param);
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
        /// Checks if a thana name already exists under a given division + district,
        /// excluding a specific ThanaId (excludeId).
        /// </summary>
        public bool IsNameExists(int divisionId, int districtId, string thanaName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId",   divisionId),
                    new SqlParameter("@DistrictId",   districtId),
                    new SqlParameter("@ThanaName",   (object?)thanaName ?? DBNull.Value),
                    new SqlParameter("@ExcludeThanaId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_Thana_IsNameExists", param);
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

        public bool IsNameExistsByDistrict(int districtId, string thanaName, int excludeId)
        {
            if (districtId <= 0) return false;
            if (string.IsNullOrWhiteSpace(thanaName)) return false;

            var list = GetByDistrict(districtId);
            foreach (var t in list)
            {
                if (t.ThanaId == excludeId) continue;
                if (string.Equals(t.ThanaName?.Trim(), thanaName.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        // ===================== COUNT ACTIVE BY DISTRICT =====================
        public bool HasActiveByDistrict(int districtId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DistrictId", districtId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_Thana_CountActiveByDistrict", param);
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
        private GeoThanaDao MapRow(DataRow row)
        {
            return new GeoThanaDao
            {
                ThanaId = row.Field<int>("ThanaId"),
                DistrictId = row.Field<int>("DistrictId"),
                DistrictName = row.Table.Columns.Contains("DistrictName")
                               ? row.Field<string>("DistrictName") ?? ""
                               : "",
                // ✅ Division
                DivisionId = row.Table.Columns.Contains("DivisionId")
                    ? row.Field<int>("DivisionId")
                    : 0,
                DivisionName = row.Table.Columns.Contains("DivisionName")
                    ? row.Field<string>("DivisionName") ?? ""
                    : "",
                DivisionIsActive = row.Table.Columns.Contains("DivisionIsActive")
                    ? row.Field<bool>("DivisionIsActive")
                    : true,

                ThanaName = row.Field<string>("ThanaName") ?? "",
                IsActive = row.Field<bool>("IsActive"),

                IsCityCorporation = row.Table.Columns.Contains("IsCityCorporation")
                                    ? row.Field<bool>("IsCityCorporation")
                                    : false,
                IsPourosova = row.Table.Columns.Contains("IsPourosova")
                                    ? row.Field<bool>("IsPourosova")
                                    : false,
                IsGeneralThana = row.Table.Columns.Contains("IsGeneralThana")
                                    ? row.Field<bool>("IsGeneralThana")
                                    : false,
                DistrictIsActive = row.Table.Columns.Contains("DistrictIsActive")
                                   ? row.Field<bool>("DistrictIsActive")
                                   : true,
                HasOfficeWiseDistrictThanaMapping = row.Table.Columns.Contains("HasOfficeWiseDistrictThanaMapping")
                    ? Convert.ToBoolean(row["HasOfficeWiseDistrictThanaMapping"])
                    : false,

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row.Table.Columns.Contains("EntryDateTime") ? row.Field<DateTime>("EntryDateTime") : DateTime.MinValue,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null,
                IsMigrateData = row.Table.Columns.Contains("IsMigrateData")
                                 ? row.Field<bool?>("IsMigrateData")
                                 : null
            };
        }

        private GeoThanaDao MapDdlRow(DataRow row)
        {
            return new GeoThanaDao
            {
                ThanaId = row.Field<int>("ThanaId"),
                ThanaName = row.Field<string>("ThanaName") ?? "",
                DistrictId = row.Table.Columns.Contains("DistrictId")
                    ? row.Field<int>("DistrictId")
                    : 0,
                DistrictName = row.Table.Columns.Contains("DistrictName")
                    ? row.Field<string>("DistrictName") ?? ""
                    : "",
                DivisionId = row.Table.Columns.Contains("DivisionId")
                    ? row.Field<int>("DivisionId")
                    : 0,
                DivisionName = row.Table.Columns.Contains("DivisionName")
                    ? row.Field<string>("DivisionName") ?? ""
                    : ""
            };
        }
    }
}
