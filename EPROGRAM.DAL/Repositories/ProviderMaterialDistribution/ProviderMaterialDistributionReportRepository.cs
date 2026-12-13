using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Interfaces.ProviderMaterialDistribution;
using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.DAO.Entities.ProviderMaterialDistribution;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.DAO.Entities.StockIn;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.ProviderMaterialDistribution
{
    public class ProviderMaterialDistributionReportRepository : IProviderMaterialDistributionReportRepository
    {
        public List<ProviderMaterialDistributionReportDao> GetDetailReport(ProviderMaterialDistributionReportFilterDao filter)
        {
            var list = new List<ProviderMaterialDistributionReportDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)filter.AreaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FieldForceUserId", (object?)filter.FieldForceUserId ?? DBNull.Value),
                    new SqlParameter("@ProviderId", (object?)filter.ProviderId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)filter.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Report_ProviderMaterialDistribution", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProviderMaterialDistributionReportDao
                    {
                        DistributionMasterId = r.Table.Columns.Contains("DistributionMasterId") && r["DistributionMasterId"] != DBNull.Value ? Convert.ToInt32(r["DistributionMasterId"]) : 0,
                        DistributionDetailId = r.Table.Columns.Contains("DistributionDetailId") && r["DistributionDetailId"] != DBNull.Value ? Convert.ToInt32(r["DistributionDetailId"]) : 0,
                        DistributionDate = r.Table.Columns.Contains("DistributionDate") ? (r["DistributionDate"]?.ToString() ?? "") : "",
                        AreaOfficeId = r.Table.Columns.Contains("AreaOfficeId") && r["AreaOfficeId"] != DBNull.Value ? Convert.ToInt32(r["AreaOfficeId"]) : 0,
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r["AreaOfficeName"]?.ToString() ?? "") : "",
                        FieldForceUserId = r.Table.Columns.Contains("FieldForceUserId") && r["FieldForceUserId"] != DBNull.Value ? Convert.ToInt32(r["FieldForceUserId"]) : 0,
                        FieldForceUserName = r.Table.Columns.Contains("FieldForceUserName") ? (r["FieldForceUserName"]?.ToString() ?? "") : "",
                        ProviderId = r.Table.Columns.Contains("ProviderId") && r["ProviderId"] != DBNull.Value ? Convert.ToInt32(r["ProviderId"]) : 0,
                        ProviderCode = r.Table.Columns.Contains("ProviderCode") ? (r["ProviderCode"]?.ToString() ?? "") : "",
                        ProviderName = r.Table.Columns.Contains("ProviderName") ? (r["ProviderName"]?.ToString() ?? "") : "",
                        ProviderMobileNo = r.Table.Columns.Contains("ProviderMobileNo") ? (r["ProviderMobileNo"]?.ToString() ?? "") : "",
                        ProductId = r.Table.Columns.Contains("ProductId") && r["ProductId"] != DBNull.Value ? Convert.ToInt32(r["ProductId"]) : 0,
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r["ProductName"]?.ToString() ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r["SAPProductCode"]?.ToString() ?? "") : "",
                        CategoryName = r.Table.Columns.Contains("CategoryName") ? (r["CategoryName"]?.ToString() ?? "") : "",
                        UOMName = r.Table.Columns.Contains("UOMName") ? (r["UOMName"]?.ToString() ?? "") : "",
                        DistributedQty = r.Table.Columns.Contains("DistributedQty") && r["DistributedQty"] != DBNull.Value ? Convert.ToDecimal(r["DistributedQty"]) : 0m,
                        Remarks = r.Table.Columns.Contains("Remarks") ? (r["Remarks"]?.ToString() ?? "") : ""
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

        public List<ProviderMaterialDistributionSummaryReportDao> GetSummaryReport(ProviderMaterialDistributionSummaryReportFilterDao filter)
        {
            var list = new List<ProviderMaterialDistributionSummaryReportDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)filter.AreaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FieldForceUserId", (object?)filter.FieldForceUserId ?? DBNull.Value),
                    new SqlParameter("@ProviderId", (object?)filter.ProviderId ?? DBNull.Value),
                    new SqlParameter("@ProductCategoryId", (object?)filter.ProductCategoryId ?? DBNull.Value),
                    new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Report_ProviderMaterialDistributionSummary", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProviderMaterialDistributionSummaryReportDao
                    {
                        AreaOfficeId = r.Table.Columns.Contains("AreaOfficeId") && r["AreaOfficeId"] != DBNull.Value ? Convert.ToInt32(r["AreaOfficeId"]) : 0,
                        AreaOfficeName = r.Table.Columns.Contains("AreaOfficeName") ? (r["AreaOfficeName"]?.ToString() ?? "") : "",
                        FieldForceUserId = r.Table.Columns.Contains("FieldForceUserId") && r["FieldForceUserId"] != DBNull.Value ? Convert.ToInt32(r["FieldForceUserId"]) : 0,
                        FieldForceUserName = r.Table.Columns.Contains("FieldForceUserName") ? (r["FieldForceUserName"]?.ToString() ?? "") : "",
                        ProviderId = r.Table.Columns.Contains("ProviderId") && r["ProviderId"] != DBNull.Value ? Convert.ToInt32(r["ProviderId"]) : 0,
                        ProviderCode = r.Table.Columns.Contains("ProviderCode") ? (r["ProviderCode"]?.ToString() ?? "") : "",
                        ProviderName = r.Table.Columns.Contains("ProviderName") ? (r["ProviderName"]?.ToString() ?? "") : "",
                        ProviderMobileNo = r.Table.Columns.Contains("ProviderMobileNo") ? (r["ProviderMobileNo"]?.ToString() ?? "") : "",
                        ProductId = r.Table.Columns.Contains("ProductId") && r["ProductId"] != DBNull.Value ? Convert.ToInt32(r["ProductId"]) : 0,
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r["ProductName"]?.ToString() ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode") ? (r["SAPProductCode"]?.ToString() ?? "") : "",
                        CategoryName = r.Table.Columns.Contains("CategoryName") ? (r["CategoryName"]?.ToString() ?? "") : "",
                        UOMName = r.Table.Columns.Contains("UOMName") ? (r["UOMName"]?.ToString() ?? "") : "",
                        DistributionCount = r.Table.Columns.Contains("DistributionCount") && r["DistributionCount"] != DBNull.Value ? Convert.ToInt32(r["DistributionCount"]) : 0,
                        TotalDistributedQty = r.Table.Columns.Contains("TotalDistributedQty") && r["TotalDistributedQty"] != DBNull.Value ? Convert.ToDecimal(r["TotalDistributedQty"]) : 0m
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

        public List<ProviderDDLDao> GetProviderDDL(int? areaOfficeId = null, int? fieldForceUserId = null)
        {
            var list = new List<ProviderDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FieldForceUserId", (object?)fieldForceUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Report_Provider_GetForDDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProviderDDLDao
                    {
                        ProviderId = r.Table.Columns.Contains("ProviderId") && r["ProviderId"] != DBNull.Value ? Convert.ToInt32(r["ProviderId"]) : 0,
                        ProviderCode = r.Table.Columns.Contains("ProviderCode") ? (r["ProviderCode"]?.ToString() ?? "") : "",
                        ProviderName = r.Table.Columns.Contains("ProviderName") ? (r["ProviderName"]?.ToString() ?? "") : "",
                        ProviderDisplayName = r.Table.Columns.Contains("ProviderDisplayName") ? (r["ProviderDisplayName"]?.ToString() ?? "") : ""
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
                        UserId = r.Table.Columns.Contains("UserId") && r["UserId"] != DBNull.Value ? Convert.ToInt32(r["UserId"]) : 0,
                        UserName = r.Table.Columns.Contains("UserName") ? (r["UserName"]?.ToString() ?? "") : ""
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
                        ProductCategoryId = r.Table.Columns.Contains("ProductCategoryId") && r["ProductCategoryId"] != DBNull.Value ? Convert.ToInt32(r["ProductCategoryId"]) : 0,
                        CategoryName = r.Table.Columns.Contains("CategoryName") ? (r["CategoryName"]?.ToString() ?? "") : ""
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
                        ProductId = r.Table.Columns.Contains("ProductId") && r["ProductId"] != DBNull.Value ? Convert.ToInt32(r["ProductId"]) : 0,
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r["ProductName"]?.ToString() ?? "") : "",
                        SAPProductCode = r.Table.Columns.Contains("SAPProductCode")
                            ? (r["SAPProductCode"]?.ToString() ?? "")
                            : (r.Table.Columns.Contains("AsapProductCode") ? (r["AsapProductCode"]?.ToString() ?? "") : ""),
                        UOMId = r.Table.Columns.Contains("UOMId") && r["UOMId"] != DBNull.Value ? Convert.ToInt32(r["UOMId"]) : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r["UOM"]?.ToString() ?? "") : ""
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
