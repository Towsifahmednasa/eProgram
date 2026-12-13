using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.DAO.Entities.StockIn;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Stock
{
    public class StockReportRepository
    {
        public List<CurrentStockReportDao> GetCurrentStockReport(CurrentStockReportFilterDao filter)
        {
            var list = new List<CurrentStockReportDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)filter.AreaOfficeId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)filter.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value),
                    new SqlParameter("@StockStatus", filter.StockStatus)
                };

                DataTable? dt = db.GetDataTable("sp_Report_CurrentStockByAreaOffice", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new CurrentStockReportDao
                    {
                        StockId = r.Field<int>("StockId"),
                        AreaOfficeId = r.Table.Columns.Contains("AreaOfficeId") ? r.Field<int?>("AreaOfficeId") : null,
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                        ChallanNo = r.Table.Columns.Contains("ChallanNo") ? (r.Field<string>("ChallanNo") ?? "") : "",
                        ChallanDate = r.Table.Columns.Contains("ChallanDate") ? (r.Field<string>("ChallanDate") ?? "") : "",
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r.Field<string>("SAPProductCode") ?? "") : "",
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        CategoryName = r.Table.Columns.Contains("CategoryName") ? (r.Field<string>("CategoryName") ?? "") : "",
                        Qty = r.Field<decimal>("Qty"),
                        AllocatedQty = r.Field<decimal>("AllocatedQty"),
                        CurrentBalance = r.Field<decimal>("CurrentBalance"),
                        Remarks = r.Table.Columns.Contains("Remarks") ? (r.Field<string>("Remarks") ?? "") : "",
                        EntryDate = r.Table.Columns.Contains("EntryDate") ? (r.Field<string>("EntryDate") ?? "") : ""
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

        public List<CurrentStockSummaryReportDao> GetCurrentStockSummaryReport(CurrentStockSummaryReportFilterDao filter)
        {
            var list = new List<CurrentStockSummaryReportDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)filter.AreaOfficeId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)filter.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value),
                    new SqlParameter("@StockStatus", filter.StockStatus)
                };

                DataTable? dt = db.GetDataTable("sp_Report_CurrentStockSummary", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new CurrentStockSummaryReportDao
                    {
                        AreaOfficeId = r.Table.Columns.Contains("AreaOfficeId") && r["AreaOfficeId"] != DBNull.Value ? Convert.ToInt32(r["AreaOfficeId"]) : null,
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r["AreaOfficeName"]?.ToString() ?? "") : "",
                        ProductId = r.Table.Columns.Contains("ProductId") && r["ProductId"] != DBNull.Value ? Convert.ToInt32(r["ProductId"]) : 0,
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r["ProductName"]?.ToString() ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r["SAPProductCode"]?.ToString() ?? "") : "",
                        UOM = r.Table.Columns.Contains("UOM") ? (r["UOM"]?.ToString() ?? "") : "",
                        CategoryName = r.Table.Columns.Contains("CategoryName") ? (r["CategoryName"]?.ToString() ?? "") : "",
                        ChallanNo = r.Table.Columns.Contains("ChallanNo") ? (r["ChallanNo"]?.ToString() ?? "") : "",
                        Qty = r.Table.Columns.Contains("Qty") && r["Qty"] != DBNull.Value ? Convert.ToDecimal(r["Qty"]) : 0m,
                        AllocatedQty = r.Table.Columns.Contains("AllocatedQty") && r["AllocatedQty"] != DBNull.Value ? Convert.ToDecimal(r["AllocatedQty"]) : 0m,
                        CurrentBalance = r.Table.Columns.Contains("CurrentBalance") && r["CurrentBalance"] != DBNull.Value ? Convert.ToDecimal(r["CurrentBalance"]) : 0m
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

        public List<PoFoAllocationReportDao> GetPoFoAllocationReport(PoFoAllocationReportFilterDao filter)
        {
            var list = new List<PoFoAllocationReportDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)filter.AreaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FieldForceUserId", (object?)filter.FieldForceUserId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)filter.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Report_PoFoStockAllocation", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new PoFoAllocationReportDao
                    {
                        PoFoAssignMasterId = r.Field<int>("PoFoAssignMasterId"),
                        PoFoAssignDetailId = r.Field<int>("PoFoAssignDetailId"),
                        AllocationDate = r.Table.Columns.Contains("AllocationDate") ? (r.Field<string>("AllocationDate") ?? "") : "",
                        AreaOfficeId = r.Field<int>("AreaOfficeId"),
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                        FieldForceUserId = r.Field<int>("FieldForceUserId"),
                        FieldForceUserName = r.Table.Columns.Contains("FieldForceUserName") ? (r.Field<string>("FieldForceUserName") ?? "") : "",
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r.Field<string>("SAPProductCode") ?? "") : "",
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        CategoryName = r.Table.Columns.Contains("CategoryName") ? (r.Field<string>("CategoryName") ?? "") : "",
                        AllocatedQty = r.Field<decimal>("AllocatedQty"),
                        AllocatedByName = r.Table.Columns.Contains("AllocatedByName") ? (r.Field<string>("AllocatedByName") ?? "") : "",
                        EntryDateTime = r.Table.Columns.Contains("EntryDateTime") ? (r.Field<string>("EntryDateTime") ?? "") : "",
                        Remarks = r.Table.Columns.Contains("Remarks") ? (r.Field<string>("Remarks") ?? "") : ""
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

        public List<PoFoAllocationSummaryReportDao> GetPoFoAllocationSummaryReport(PoFoAllocationSummaryReportFilterDao filter)
        {
            var list = new List<PoFoAllocationSummaryReportDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)filter.AreaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FieldForceUserId", (object?)filter.FieldForceUserId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)filter.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Report_PoFoAllocationSummary", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new PoFoAllocationSummaryReportDao
                    {
                        AreaOfficeId = r.Field<int>("AreaOfficeId"),
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r.Field<string>("AreaOfficeName") ?? "") : "",
                        FieldForceUserId = r.Field<int>("FieldForceUserId"),
                        FieldForceUserName = r.Table.Columns.Contains("FieldForceUserName") ? (r.Field<string>("FieldForceUserName") ?? "") : "",
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r.Field<string>("SAPProductCode") ?? "") : "",
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        CategoryName = r.Table.Columns.Contains("CategoryName") ? (r.Field<string>("CategoryName") ?? "") : "",
                        TotalAllocatedQty = r.Field<decimal>("TotalAllocatedQty")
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

        public List<ProductCategoryDDLDao> GetProductCategoryDDL()
        {
            var list = new List<ProductCategoryDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProductCategory_GetAllForDDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProductCategoryDDLDao
                    {
                        ProductCategoryId = r.Field<int>("ProductCategoryId"),
                        CategoryName = r.Field<string>("CategoryName") ?? ""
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
