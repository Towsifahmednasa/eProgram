using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramProductsSalesReport;

namespace EPROGRAM.DAL.Repositories.ProgramProductsSalesReport
{
    public class ProgramProductsSalesReportRepository
    {
        public ProgramProductsSalesReportResultDto GetReportData(ProgramProductsSalesReportFilterDao filter)
        {
            var result = new ProgramProductsSalesReportResultDto
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", SqlDbType.Date) { Value = (object?)filter.FromDate?.Date ?? DBNull.Value },
                    new SqlParameter("@ToDate", SqlDbType.Date) { Value = (object?)filter.ToDate?.Date ?? DBNull.Value },
                    new SqlParameter("@Office", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(filter.Office) ? DBNull.Value : (object)filter.Office.Trim() },
                    new SqlParameter("@ProductList", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(filter.ProductList) ? DBNull.Value : (object)filter.ProductList.Trim() },
                    new SqlParameter("@SearchText", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(filter.SearchText) ? DBNull.Value : (object)filter.SearchText.Trim() },
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber },
                    new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize },
                    new SqlParameter("@IsExport", SqlDbType.Bit) { Value = filter.IsExport }
                };

                DataSet? ds = db.GetDataSet("sp_ProgramProductsSalesReport_GetList", parameters, true);

                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dtRows = ds.Tables[0];
                    if (dtRows.Rows.Count > 0 && dtRows.Columns.Contains("TotalCount") && dtRows.Rows[0]["TotalCount"] != DBNull.Value)
                    {
                        result.TotalCount = Convert.ToInt32(dtRows.Rows[0]["TotalCount"]);
                    }

                    foreach (DataRow row in dtRows.Rows)
                    {
                        result.Items.Add(new ProgramProductsSalesReportRowDao
                        {
                            SL = row.Table.Columns.Contains("SL") && row["SL"] != DBNull.Value ? Convert.ToInt64(row["SL"]) : 0,
                            Office = row.Table.Columns.Contains("Office") && row["Office"] != DBNull.Value ? row["Office"].ToString()?.Trim() ?? string.Empty : string.Empty,
                            ProductName = row.Table.Columns.Contains("ProductName") && row["ProductName"] != DBNull.Value ? row["ProductName"].ToString()?.Trim() ?? string.Empty : string.Empty,
                            POSalesQuantity = row.Table.Columns.Contains("POSalesQuantity") && row["POSalesQuantity"] != DBNull.Value ? Convert.ToInt32(row["POSalesQuantity"]) : 0,
                            OtherSalesQuantity = row.Table.Columns.Contains("OtherSalesQuantity") && row["OtherSalesQuantity"] != DBNull.Value ? Convert.ToInt32(row["OtherSalesQuantity"]) : 0,
                            TotalSalesQuantity = row.Table.Columns.Contains("TotalSalesQuantity") && row["TotalSalesQuantity"] != DBNull.Value ? Convert.ToInt32(row["TotalSalesQuantity"]) : 0
                        });
                    }

                    if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        DataRow summaryRow = ds.Tables[1].Rows[0];
                        result.Summary = new ProgramProductsSalesReportSummaryDao
                        {
                            TotalPOSalesQuantity = summaryRow.Table.Columns.Contains("TotalPOSalesQuantity") && summaryRow["TotalPOSalesQuantity"] != DBNull.Value ? Convert.ToInt64(summaryRow["TotalPOSalesQuantity"]) : 0,
                            TotalOtherSalesQuantity = summaryRow.Table.Columns.Contains("TotalOtherSalesQuantity") && summaryRow["TotalOtherSalesQuantity"] != DBNull.Value ? Convert.ToInt64(summaryRow["TotalOtherSalesQuantity"]) : 0,
                            GrandTotalSalesQuantity = summaryRow.Table.Columns.Contains("GrandTotalSalesQuantity") && summaryRow["GrandTotalSalesQuantity"] != DBNull.Value ? Convert.ToInt64(summaryRow["GrandTotalSalesQuantity"]) : 0,
                            TotalRecords = summaryRow.Table.Columns.Contains("TotalRecords") && summaryRow["TotalRecords"] != DBNull.Value ? Convert.ToInt32(summaryRow["TotalRecords"]) : 0
                        };
                    }
                }

                db.SqlConnectionClose();
                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<string> GetOffices()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProgramProductsSalesReport_GetOffices");
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Office"] != DBNull.Value)
                        {
                            string val = row["Office"].ToString()?.Trim() ?? string.Empty;
                            if (!string.IsNullOrEmpty(val))
                                list.Add(val);
                        }
                    }
                }

                db.SqlConnectionClose();
                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<string> GetProducts()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProgramProductsSalesReport_GetProducts");
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["ProductName"] != DBNull.Value)
                        {
                            string val = row["ProductName"].ToString()?.Trim() ?? string.Empty;
                            if (!string.IsNullOrEmpty(val))
                                list.Add(val);
                        }
                    }
                }

                db.SqlConnectionClose();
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
