using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Stock;
using ProductDDLDao = EPROGRAM.DAO.Entities.StockIn.ProductDDLDao;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace EPROGRAM.DAL.Repositories.Stock
{
    public class StockAllocationRepository
    {
        public int SaveWithDetails(StockAllocationDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.MaterialAssignMasterId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.MaterialAssignMasterId = InsertMaster(model, db);

                    if (model.MaterialAssignMasterId <= 0)
                        throw new InvalidOperationException("Insert failed.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = UpdateMaster(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                //DeleteDetails(model.MaterialAssignMasterId, db);

                foreach (var d in (model.Details ?? new List<StockAllocationDetailDao>())
                    .Where(x => x.ProductId > 0 && x.AssignQuantity > 0))
                {
                    InsertDetail(model.MaterialAssignMasterId, d.ProductId, d.AssignQuantity, db);
                }

                db.SqlConnectionClose();
                return model.MaterialAssignMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<StockAllocationDao> GetAll()
        {
            var list = new List<StockAllocationDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_MaterialAssign_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockAllocationDao
                    {
                        MaterialAssignMasterId = r.Field<int>("MaterialAssignMasterId"),
                        AreaOfficeId = r.Field<int>("AreaOfficeId"),
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                        AllocationDate = r.Table.Columns.Contains("AllocationDate") ? r.Field<DateTime?>("AllocationDate") : null,
                        UserId = r.Table.Columns.Contains("UserId") ? r.Field<int>("UserId") : 0,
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

        public StockAllocationDao? GetById(int materialAssignMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@MaterialAssignMasterId", materialAssignMasterId) };
                DataTable? dt = db.GetDataTable("sp_MaterialAssign_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                var r = dt.Rows[0];
                return new StockAllocationDao
                {
                    MaterialAssignMasterId = r.Field<int>("MaterialAssignMasterId"),
                    AreaOfficeId = r.Field<int>("AreaOfficeId"),
                    AllocationDate = r.Table.Columns.Contains("AllocationDate") ? r.Field<DateTime?>("AllocationDate") : null,
                    UserId = r.Table.Columns.Contains("UserId") ? r.Field<int>("UserId") : 0,
                    Remarks = r.Table.Columns.Contains("Remarks") ? r.Field<string?>("Remarks") : null
                };
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<StockAllocationDetailDao> GetDetails(int materialAssignMasterId)
        {
            var list = new List<StockAllocationDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@MaterialAssignMasterId", materialAssignMasterId) };
                DataTable? dt = db.GetDataTable("sp_MaterialAssign_GetDetailsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockAllocationDetailDao
                    {
                        MaterialAssignDetailId = r.Field<int>("MaterialAssignDetailId"),
                        MaterialAssignMasterId = r.Field<int>("MaterialAssignMasterId"),
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        AssignQuantity = r.Table.Columns.Contains("AssignQuantity") ? Convert.ToDecimal(r["AssignQuantity"]) : 0,
                        AvailableQty = 0 // available qty can be filled from cached/UI data later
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

        public List<StockAllocationDetailDao> GetAreaOfficeProducts(int areaOfficeId)
        {
            var list = new List<StockAllocationDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@AreaOfficeId", areaOfficeId) };
                DataTable? dt = db.GetDataTable("sp_MaterialAssign_GetAreaOfficeProducts", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new StockAllocationDetailDao
                    {
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        AvailableQty = r.Table.Columns.Contains("AvailableQty") ? Convert.ToDecimal(r["AvailableQty"]) : 0,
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

        public int InsertMaster(StockAllocationDao m)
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

        public int InsertMaster(StockAllocationDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@AreaOfficeId", m.AreaOfficeId),
                new SqlParameter("@AllocationDate", (object?)m.AllocationDate ?? DBNull.Value),
                new SqlParameter("@UserId", m.UserId),
                new SqlParameter("@Remarks", (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@EntryBy", (object?)m.EntryBy ?? DBNull.Value)
            };

            int newId = db.SaveDataReturnPrimaryKey("sp_MaterialAssign_InsertMaster", param);
            return newId;
        }

        public bool UpdateMaster(StockAllocationDao m)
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

        public bool UpdateMaster(StockAllocationDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@MaterialAssignMasterId", m.MaterialAssignMasterId),
                new SqlParameter("@AreaOfficeId", m.AreaOfficeId),
                new SqlParameter("@AllocationDate", (object?)m.AllocationDate ?? DBNull.Value),
                new SqlParameter("@UserId", m.UserId),
                new SqlParameter("@Remarks", (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@UpdateBy", (object?)m.UpdateBy ?? DBNull.Value)
            };

            bool ok = db.UpdateData("sp_MaterialAssign_UpdateMaster", param);
            return ok;
        }

        public bool DeleteDetails(int materialAssignMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = DeleteDetails(materialAssignMasterId, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool DeleteDetails(int materialAssignMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter> { new SqlParameter("@MaterialAssignMasterId", materialAssignMasterId) };
            bool ok = db.UpdateData("sp_MaterialAssign_DeleteDetailsByMaster", param);
            return ok;
        }

        public int InsertDetail(int masterId, int productId, decimal qty)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = InsertDetail(masterId, productId, qty, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int InsertDetail(int masterId, int productId, decimal qty, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@MaterialAssignMasterId", masterId),
                new SqlParameter("@ProductId", productId),
                new SqlParameter("@AssignQuantity", qty)
            };

            int newId = db.SaveDataReturnPrimaryKey("sp_MaterialAssign_InsertDetail", param);
            return newId;
        }

        public bool Delete(int materialAssignMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@MaterialAssignMasterId", materialAssignMasterId) };
                bool ok = db.UpdateData("sp_MaterialAssign_Delete", param);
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

        public List<FieldForceUserDao> GetFieldForceDDL()
        {
            var list = new List<FieldForceUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_AuthUser_FieldForceDDL");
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
