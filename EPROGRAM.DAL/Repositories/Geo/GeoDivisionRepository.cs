using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAO.Entities.Office;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAL.Repositories.Geo
{
    public class GeoDivisionRepository
    {
        // ===================== GET ALL =====================
        public List<GeoDivisionDao> GetAll()
        {
            var list = new List<GeoDivisionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Geo_Division_GetAll");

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
        public GeoDivisionDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId", id)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_Division_GetById", param);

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

        // ===================== INSERT =====================
        public int Insert(GeoDivisionDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionName", entity.DivisionName),
                    new SqlParameter("@IsActive",   entity.IsActive),
                    new SqlParameter("@EntryBy",   (object?)entity.EntryBy ?? DBNull.Value),
                    // যদি SP সাপোর্ট করে তাহলে uncomment করো:
                    // new SqlParameter("@IsMigrateData", (object?)entity.IsMigrateData ?? DBNull.Value)
                };

                int id = db.SaveDataReturnPrimaryKey("sp_Geo_Division_Insert", param);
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
        public bool Update(GeoDivisionDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId",   entity.DivisionId),
                    new SqlParameter("@DivisionName", entity.DivisionName),
                    new SqlParameter("@IsActive",     entity.IsActive),
                    new SqlParameter("@UpdateBy",    (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_Geo_Division_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ===================== SOFT DELETE (IsActive = 0) =====================
        public bool SoftDelete(int id, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId", id),
                    new SqlParameter("@UpdateBy",  userId)
                };

                bool ok = db.UpdateData("sp_Geo_Division_SoftDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ===================== HARD DELETE =====================
        public bool HardDelete(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionId", id)
                };

                bool ok = db.DeleteData("sp_Geo_Division_HardDelete", param);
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
        /// Checks if a geo division name already exists, excluding a given Id
        /// (use excludeId = 0 for new insert).
        /// </summary>
        public bool IsNameExists(string divisionName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionName", (object?)divisionName ?? DBNull.Value),
                    new SqlParameter("@ExcludeId",    excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_Geo_Division_IsNameExists", param);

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

        // ===================== MAP ROW =====================
        private GeoDivisionDao MapRow(DataRow row)
        {
            return new GeoDivisionDao
            {
                DivisionId = row.Field<int>("DivisionId"),
                DivisionName = row.Field<string>("DivisionName") ?? string.Empty,
                IsActive = row.Field<bool>("IsActive"),
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row.Field<DateTime>("EntryDateTime"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null,
                IsMigrateData = row.Table.Columns.Contains("IsMigrateData")
                                  ? row.Field<bool?>("IsMigrateData")
                                  : null,
                HasChild = row.Table.Columns.Contains("HasChild")
           ? row.Field<int>("HasChild") == 1
           : false,

                HasActiveChild = row.Table.Columns.Contains("HasActiveChild")
           ? row.Field<int>("HasActiveChild") == 1
           : false


            };
        }
    }
}
