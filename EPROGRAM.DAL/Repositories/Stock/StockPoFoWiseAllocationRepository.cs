using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Stock;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace EPROGRAM.DAL.Repositories.Stock
{
    public class StockPoFoWiseAllocationRepository
    {
        public int SaveWithDetails(StockPoFoWiseAllocationDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.PoFoAssignMasterId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.PoFoAssignMasterId = InsertMaster(model, db);

                    if (model.PoFoAssignMasterId <= 0)
                        throw new InvalidOperationException("Insert failed.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = UpdateMaster(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                // Delete old details if any (handled in Update SP or explicitly)
                DeleteDetails(model.PoFoAssignMasterId, db);

                foreach (var d in (model.Details ?? new List<StockPoFoWiseAllocationDetailDao>())
                    .Where(x => x.ProductId > 0 && x.AssignQuantity > 0))
                {
                    InsertDetail(model.PoFoAssignMasterId, d.ProductId, d.AssignQuantity, currentUserId, db);
                }

                db.SqlConnectionClose();
                return model.PoFoAssignMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<StockPoFoWiseAllocationDao> GetAll()
        {
            var list = new List<StockPoFoWiseAllocationDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_MaterialPoFoWiseAssign_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockPoFoWiseAllocationDao
                    {
                        PoFoAssignMasterId = r.Field<int>("PoFoAssignMasterId"),
                        AreaOfficeId = r.Field<int>("AreaOfficeId"),
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                        AllocationDate = r.Table.Columns.Contains("AllocationDate") ? r.Field<DateTime?>("AllocationDate") : null,
                        FieldForceUserId = r.Table.Columns.Contains("FieldForceUserId") ? r.Field<int>("FieldForceUserId") : 0,
                        FieldForceUserName = r.Table.Columns.Contains("FieldForceUserName") ? (r.Field<string>("FieldForceUserName") ?? "") : "",
                        Remarks = r.Table.Columns.Contains("Remarks") ? r.Field<string?>("Remarks") : null,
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

        public StockPoFoWiseAllocationDao? GetById(int poFoAssignMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@PoFoAssignMasterId", poFoAssignMasterId) };
                DataTable? dt = db.GetDataTable("sp_MaterialPoFoWiseAssign_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                var r = dt.Rows[0];
                return new StockPoFoWiseAllocationDao
                {
                    PoFoAssignMasterId = r.Field<int>("PoFoAssignMasterId"),
                    AreaOfficeId = r.Field<int>("AreaOfficeId"),
                    AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                    AllocationDate = r.Table.Columns.Contains("AllocationDate") ? r.Field<DateTime?>("AllocationDate") : null,
                    FieldForceUserId = r.Table.Columns.Contains("FieldForceUserId") ? r.Field<int>("FieldForceUserId") : 0,
                    FieldForceUserName = r.Table.Columns.Contains("FieldForceUserName") ? (r.Field<string>("FieldForceUserName") ?? "") : "",
                    Remarks = r.Table.Columns.Contains("Remarks") ? r.Field<string?>("Remarks") : null
                };
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<StockPoFoWiseAllocationDetailDao> GetDetails(int poFoAssignMasterId)
        {
            var list = new List<StockPoFoWiseAllocationDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@PoFoAssignMasterId", poFoAssignMasterId) };
                DataTable? dt = db.GetDataTable("sp_MaterialPoFoWiseAssign_GetDetailsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockPoFoWiseAllocationDetailDao
                    {
                        PoFoAssignDetailId = r.Field<int>("PoFoAssignDetailId"),
                        PoFoAssignMasterId = r.Field<int>("PoFoAssignMasterId"),
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r.Field<string>("SAPProductCode") ?? "") : "",
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        AssignQuantity = r.Table.Columns.Contains("AssignQuantity") ? Convert.ToDecimal(r["AssignQuantity"]) : 0,
                        CurrentStock = 0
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

        public List<StockPoFoWiseAllocationDetailDao> GetAreaOfficeProductsWithCurrentStock(int areaOfficeId, int poFoAssignMasterId = 0)
        {
            var list = new List<StockPoFoWiseAllocationDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", areaOfficeId),
                    new SqlParameter("@PoFoAssignMasterId", poFoAssignMasterId)
                };
                DataTable? dt = db.GetDataTable("sp_MaterialPoFoWiseAssign_GetAreaOfficeProductsWithCurrentStock", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockPoFoWiseAllocationDetailDao
                    {
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r.Field<string>("SAPProductCode") ?? "") : "",
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        CurrentStock = r.Table.Columns.Contains("CurrentStock") ? Convert.ToDecimal(r["CurrentStock"]) : 0,
                        AssignQuantity = 0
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

        public int InsertMaster(StockPoFoWiseAllocationDao m)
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

        public int InsertMaster(StockPoFoWiseAllocationDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@AreaOfficeId", m.AreaOfficeId),
                new SqlParameter("@AllocationDate", (object?)m.AllocationDate ?? DBNull.Value),
                new SqlParameter("@FieldForceUserId", m.FieldForceUserId),
                new SqlParameter("@Remarks", (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@EntryBy", (object?)m.EntryBy ?? DBNull.Value)
            };

            int newId = db.SaveDataReturnPrimaryKey("sp_MaterialPoFoWiseAssign_InsertMaster", param);
            return newId;
        }

        public bool UpdateMaster(StockPoFoWiseAllocationDao m)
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

        public bool UpdateMaster(StockPoFoWiseAllocationDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@PoFoAssignMasterId", m.PoFoAssignMasterId),
                new SqlParameter("@AreaOfficeId", m.AreaOfficeId),
                new SqlParameter("@AllocationDate", (object?)m.AllocationDate ?? DBNull.Value),
                new SqlParameter("@FieldForceUserId", m.FieldForceUserId),
                new SqlParameter("@Remarks", (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@UpdateBy", (object?)m.UpdateBy ?? DBNull.Value)
            };

            bool ok = db.UpdateData("sp_MaterialPoFoWiseAssign_UpdateMaster", param);
            return ok;
        }

        public bool DeleteDetails(int poFoAssignMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = DeleteDetails(poFoAssignMasterId, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool DeleteDetails(int poFoAssignMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter> { new SqlParameter("@PoFoAssignMasterId", poFoAssignMasterId) };
            bool ok = db.UpdateData("sp_MaterialPoFoWiseAssign_DeleteDetailsByMaster", param);
            return ok;
        }

        public int InsertDetail(int masterId, int productId, decimal qty, int? entryBy = null, DataAccessManager? db = null)
        {
            bool localConn = false;
            if (db == null)
            {
                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                localConn = true;
            }

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@PoFoAssignMasterId", masterId),
                    new SqlParameter("@ProductId", productId),
                    new SqlParameter("@AssignQuantity", qty),
                    new SqlParameter("@EntryBy", (object?)entryBy ?? DBNull.Value)
                };

                int newId = db.SaveDataReturnPrimaryKey("sp_MaterialPoFoWiseAssign_InsertDetail", param);
                if (localConn) db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                if (localConn) db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Delete(int poFoAssignMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@PoFoAssignMasterId", poFoAssignMasterId) };
                bool ok = db.UpdateData("sp_MaterialPoFoWiseAssign_Delete", param);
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

        public List<FieldForceUserDao> GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null)
        {
            var list = new List<FieldForceUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_AuthUser_GetFieldForceByAreaOffice", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new FieldForceUserDao
                    {
                        UserId = r.Field<int>("UserId"),
                        UserName = r.Field<string>("UserName") ?? ""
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
