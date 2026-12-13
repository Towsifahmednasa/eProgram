using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Product;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Product
{
    public class ProductTypeRepository
    {
        // ===================== GET ALL =====================
        public List<ProductTypeDao> GetAll()
        {
            var list = new List<ProductTypeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProductType_GetList");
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
        public ProductTypeDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductTypeId", id)
                };

                DataTable? dt = db.GetDataTable("sp_ProductType_GetById", param);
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
        public int Insert(ProductTypeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductTypeName", entity.ProductTypeName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
                };

                int id = db.SaveDataReturnPrimaryKey("sp_ProductType_Insert", param);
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
        public bool Update(ProductTypeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductTypeId", entity.ProductTypeId),
                    new SqlParameter("@ProductTypeName", entity.ProductTypeName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_ProductType_Update", param);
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
        public bool SoftDelete(int id, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductTypeId", id),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData("sp_ProductType_SoftDelete", param);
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
                    new SqlParameter("@ProductTypeId", id)
                };

                bool ok = db.DeleteData("sp_ProductType_HardDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ===================== DUPLICATE CHECK =====================
        public bool IsNameExists(string productTypeName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductTypeName", (object?)productTypeName ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_ProductType_IsNameExists", param);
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
        private ProductTypeDao MapRow(DataRow row)
        {
            return new ProductTypeDao
            {
                ProductTypeId = row.Field<int>("ProductTypeId"),
                ProductTypeName = row.Table.Columns.Contains("ProductTypeName") ? (row.Field<string>("ProductTypeName") ?? string.Empty) : string.Empty,
                IsActive = row.Table.Columns.Contains("IsActive") ? (row.Field<bool?>("IsActive") ?? true) : true,
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") ? row.Field<DateTime?>("EntryDate") : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null,
                HasChild = row.Table.Columns.Contains("HasChild") && Convert.ToInt32(row["HasChild"]) == 1,
                HasActiveChild = row.Table.Columns.Contains("HasActiveChild") && Convert.ToInt32(row["HasActiveChild"]) == 1
            };
        }
    }
}
