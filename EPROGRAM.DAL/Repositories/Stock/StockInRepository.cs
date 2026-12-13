using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.StockIn;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAL.Repositories.StockIn
{
    public class StockInRepository
    {
        public int SaveWithDetails(StockInDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.StockMasterId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.StockMasterId = InsertMaster(model, db);
                    if (model.StockMasterId <= 0)
                        throw new InvalidOperationException("Insert failed.");
                    
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = UpdateMaster(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                foreach (var d in (model.Details ?? new List<StockInDetailDao>())
                    .Where(x => x.ProductId > 0 && x.Qty > 0))
                {
                    InsertDetail(model.StockMasterId, d.ProductId, d.Qty, db);
                }

                db.SqlConnectionClose();
                return model.StockMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SaveProductWiseAllocation(ProductWiseStockInDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var allocList = (model.Allocations ?? new List<AreaOfficeStockAllocationDao>())
                    .Where(x => x.AreaOfficeId > 0 && x.Qty > 0)
                    .Select(x => new { AreaOfficeId = x.AreaOfficeId, Qty = x.Qty })
                    .ToList();

                string allocationsJson = System.Text.Json.JsonSerializer.Serialize(allocList);

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProductId", model.ProductId),
                    new SqlParameter("@ChallanNo", (object?)model.ChallanNo ?? DBNull.Value),
                    new SqlParameter("@ChallanDate", (object?)model.ChallanDate ?? DBNull.Value),
                    new SqlParameter("@StockInDate", (object?)model.StockInDate ?? (object?)model.ChallanDate ?? DBNull.Value),
                    new SqlParameter("@Remarks", (object?)model.Remarks ?? DBNull.Value),
                    new SqlParameter("@EntryBy", currentUserId),
                    new SqlParameter("@AreaAllocationsJson", allocationsJson)
                };

                bool ok = db.UpdateData("sp_StockIn_InsertProductWiseAllocation", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<StockInDao> GetAll()
        {
            var list = new List<StockInDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_StockIn_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockInDao
                    {
                        StockMasterId = r.Field<int>("StockMasterId"),
                        AreaOfficeId = r.Field<int>("AreaOfficeId"),
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                        ChallanNo = r.Table.Columns.Contains("ChallanNo") ? (r.Field<string>("ChallanNo") ?? "") : "",
                        ChallanDate = r.Table.Columns.Contains("ChallanDate") ? r.Field<DateTime?>("ChallanDate") : null,
                        StockInDate = r.Table.Columns.Contains("StockInDate") ? r.Field<DateTime?>("StockInDate") : null,
                        Remarks = r.Table.Columns.Contains("Remarks") ? r.Field<string?>("Remarks") : null,
                        ApprovalStatus = r.Table.Columns.Contains("ApprovalStatus") ? (r["ApprovalStatus"] != DBNull.Value ? Convert.ToInt32(r["ApprovalStatus"]) : 1) : 1,
                        ApprovalStatusText = r.Table.Columns.Contains("ApprovalStatusText") ? (r.Field<string>("ApprovalStatusText") ?? "Pending") : "Pending",
                        TotalItem = r.Table.Columns.Contains("TotalItem") ? Convert.ToInt32(r["TotalItem"]) : 0,
                        TotalQty = r.Table.Columns.Contains("TotalQty") ? Convert.ToDecimal(r["TotalQty"]) : 0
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

        public StockInDao? GetById(int stockMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@StockMasterId", stockMasterId) };
                DataTable? dt = db.GetDataTable("sp_StockIn_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                var r = dt.Rows[0];
                return new StockInDao
                {
                    StockMasterId = r.Field<int>("StockMasterId"),
                    AreaOfficeId = r.Field<int>("AreaOfficeId"),
                    AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                    ChallanNo = r.Table.Columns.Contains("ChallanNo") ? (r.Field<string>("ChallanNo") ?? "") : "",
                    ChallanDate = r.Table.Columns.Contains("ChallanDate") ? r.Field<DateTime?>("ChallanDate") : null,
                    StockInDate = r.Table.Columns.Contains("StockInDate") ? r.Field<DateTime?>("StockInDate") : null,
                    Remarks = r.Table.Columns.Contains("Remarks") ? r.Field<string?>("Remarks") : null,
                    ApprovalStatus = r.Table.Columns.Contains("ApprovalStatus") ? (r["ApprovalStatus"] != DBNull.Value ? Convert.ToInt32(r["ApprovalStatus"]) : 1) : 1,
                    ApprovalStatusText = r.Table.Columns.Contains("ApprovalStatusText") ? (r.Field<string>("ApprovalStatusText") ?? "Pending") : "Pending"
                };
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<StockInDetailDao> GetDetails(int stockMasterId)
        {
            var list = new List<StockInDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@StockMasterId", stockMasterId) };
                DataTable? dt = db.GetDataTable("sp_StockIn_GetDetailsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockInDetailDao
                    {
                        StockDetailId = r.Field<int>("StockDetailId"),
                        StockMasterId = r.Field<int>("StockMasterId"),
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") 
                            ? (r.Field<string>("SAPProductCode") ?? "") 
                            : (r.Table.Columns.Contains("AsapProductCode") ? (r.Field<string>("AsapProductCode") ?? "") : ""),
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        Qty = Convert.ToDecimal(r["Qty"])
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

        public int InsertMaster(StockInDao m)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = InsertMaster(m, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int InsertMaster(StockInDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@AreaOfficeId", m.AreaOfficeId),
                new SqlParameter("@ChallanNo",    (object?)m.ChallanNo ?? DBNull.Value),
                new SqlParameter("@ChallanDate",  (object?)m.ChallanDate ?? DBNull.Value),
                new SqlParameter("@StockInDate",  (object?)m.StockInDate ?? (object?)m.ChallanDate ?? DBNull.Value),
                new SqlParameter("@Remarks",      (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@EntryBy",      (object?)m.EntryBy ?? DBNull.Value)
            };

            int newId = db.SaveDataReturnPrimaryKey("sp_StockIn_InsertMaster", param);
            return newId;
        }

        public bool UpdateMaster(StockInDao m)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = UpdateMaster(m, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool UpdateMaster(StockInDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@StockMasterId", m.StockMasterId),
                new SqlParameter("@AreaOfficeId",  m.AreaOfficeId),
                new SqlParameter("@ChallanNo",    (object?)m.ChallanNo ?? DBNull.Value),
                new SqlParameter("@ChallanDate",  (object?)m.ChallanDate ?? DBNull.Value),
                new SqlParameter("@StockInDate",  (object?)m.StockInDate ?? (object?)m.ChallanDate ?? DBNull.Value),
                new SqlParameter("@Remarks",       (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@UpdateBy",      (object?)m.UpdateBy ?? DBNull.Value)
            };

            bool ok = db.UpdateData("sp_StockIn_UpdateMaster", param);
            return ok;
        }

        public bool DeleteDetails(int stockMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = DeleteDetails(stockMasterId, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool DeleteDetails(int stockMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter> { new SqlParameter("@StockMasterId", stockMasterId) };
            bool ok = db.UpdateData("sp_StockIn_DeleteDetailsByMaster", param);
            return ok;
        }

        public int InsertDetail(int stockMasterId, int productId, decimal qty)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = InsertDetail(stockMasterId, productId, qty, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int InsertDetail(int stockMasterId, int productId, decimal qty, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@StockMasterId", stockMasterId),
                new SqlParameter("@ProductId", productId),
                new SqlParameter("@Qty", qty)
            };

            int newId = db.SaveDataReturnPrimaryKey("sp_StockIn_InsertDetail", param);
            return newId;
        }

        public bool Delete(int stockMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@StockMasterId", stockMasterId) };
                bool ok = db.UpdateData("sp_StockIn_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<AreaOfficeDao> GetAreaOfficeDDL()
        {
            var list = new List<AreaOfficeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_AreaOffice_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new AreaOfficeDao
                    {
                        AreaOfficeId = r.Field<int>("AreaOfficeId"),
                        AreaOfficeName = r.Field<string>("AreaOfficeName") ?? ""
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

        public List<ProductDDLDao> GetProductDDL()
        {
            var list = new List<ProductDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Product_GetAllForDDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProductDDLDao
                    {
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Field<string>("ProductName") ?? "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") 
                            ? (r.Field<string>("SAPProductCode") ?? "") 
                            : (r.Table.Columns.Contains("AsapProductCode") ? (r.Field<string>("AsapProductCode") ?? "") : ""),
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : ""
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
    }
}
