using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Product;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAL.Repositories.Product
{
    public class ProductRepository
    {
        // ----------- Product CRUD -----------

        public List<ProductDao> GetAll()
        {
            var list = new List<ProductDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Product_GetAll");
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

        public ProductDao? GetById(int productId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductId", productId)
                };

                DataTable? dt = db.GetDataTable("sp_Product_GetById", param);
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

        public int Insert(ProductDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AsapProductCode", (object?)entity.AsapProductCode ?? DBNull.Value),
                    new SqlParameter("@ProductName", entity.ProductName),
                    new SqlParameter("@UOMId", (object?)entity.UOMId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)entity.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductTypeId", (object?)entity.ProductTypeId ?? DBNull.Value),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
                };

                // SaveDataReturnPrimaryKey already exists in your DAL
                int id = db.SaveDataReturnPrimaryKey("sp_Product_Insert", param);
                db.SqlConnectionClose();
                return id;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(ProductDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductId", entity.ProductId),
                    new SqlParameter("@AsapProductCode", (object?)entity.AsapProductCode ?? DBNull.Value),
                    new SqlParameter("@ProductName", entity.ProductName),
                    new SqlParameter("@UOMId", (object?)entity.UOMId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)entity.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductTypeId", (object?)entity.ProductTypeId ?? DBNull.Value),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_Product_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Delete(int productId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductId", productId)
                };

                bool ok = db.UpdateData("sp_Product_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(string productName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductName", (object?)productName ?? DBNull.Value),
                    new SqlParameter("@ExcludeProductId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_Product_IsNameExists", param);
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

        public bool IsAsapProductCodeExists(string asapProductCode, int excludeId)
        {
            if (string.IsNullOrWhiteSpace(asapProductCode)) return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AsapProductCode", asapProductCode.Trim()),
                    new SqlParameter("@ExcludeProductId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_Product_IsAsapProductCodeExists", param);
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

        // ----------- DDL -----------

        public DataTable? GetAllUOM_DT()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("sp_UOM_GetAll");
                db.SqlConnectionClose();
                return dt;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public DataTable? GetAllCategory_DT()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("sp_ProductCategory_GetAll");
                db.SqlConnectionClose();
                return dt;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public DataTable? GetAllType_DT()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("sp_ProductType_GetAll");
                db.SqlConnectionClose();
                return dt;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------- Mapper -----------

        private ProductDao MapRow(DataRow row)
        {
            return new ProductDao
            {
                ProductId = row.Table.Columns.Contains("ProductId") ? row.Field<int>("ProductId") : 0,
                AsapProductCode = row.Table.Columns.Contains("AsapProductCode") ? (row.Field<string>("AsapProductCode") ?? "") : "",
                ProductName = row.Table.Columns.Contains("ProductName") ? (row.Field<string>("ProductName") ?? "") : "",

                UOMId = row.Table.Columns.Contains("UOMId") ? row.Field<int?>("UOMId") : null,
                UOM = row.Table.Columns.Contains("UOM") ? (row.Field<string>("UOM") ?? "") : "",

                ProductCategoryId = row.Table.Columns.Contains("ProductCategoryId") ? row.Field<int?>("ProductCategoryId") : null,
                CategoryName = row.Table.Columns.Contains("CategoryName") ? (row.Field<string>("CategoryName") ?? "") : "",

                ProductTypeId = row.Table.Columns.Contains("ProductTypeId") ? row.Field<int?>("ProductTypeId") : null,
                ProductTypeName = row.Table.Columns.Contains("ProductTypeName") ? (row.Field<string>("ProductTypeName") ?? "") : "",

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") ? row.Field<DateTime?>("EntryDate") : null,

                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null
            };
        }
    }
}
