using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.POSalesAnalysisReport;

namespace EPROGRAM.DAL.Repositories.POSalesAnalysisReport
{
    public class POSalesAnalysisReportRepository
    {
        public POSalesAnalysisReportFilterDropdownsDto GetFilterDropdowns()
        {
            var dto = new POSalesAnalysisReportFilterDropdownsDto();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataSet? ds = db.GetDataSet("dbo.sp_POSalesAnalysisReport_GetFilters", true);
                db.SqlConnectionClose();

                if (ds == null) return dto;

                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        string val = ReadString(row, "Office");
                        if (!string.IsNullOrEmpty(val)) dto.Offices.Add(val);
                    }
                }

                if (ds.Tables.Count > 1)
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        string val = ReadString(row, "Category");
                        if (!string.IsNullOrEmpty(val)) dto.Categories.Add(val);
                    }
                }

                if (ds.Tables.Count > 2)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        string val = ReadString(row, "Product");
                        if (!string.IsNullOrEmpty(val))
                        {
                            dto.ProductItems.Add(new POSalesProductItemDao
                            {
                                Product = val,
                                ProductCode = ReadString(row, "ProductCode"),
                                Category = ReadString(row, "Category")
                            });
                        }
                    }
                }

                return dto;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public POSalesAnalysisReportResultDto GetReportData(POSalesAnalysisReportFilterDao filter)
        {
            var result = new POSalesAnalysisReportResultDto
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
                    new SqlParameter("@RowBy", SqlDbType.NVarChar, 20) { Value = string.IsNullOrWhiteSpace(filter.RowBy) ? "Area" : filter.RowBy.Trim() },
                    new SqlParameter("@ColumnBy", SqlDbType.NVarChar, 20) { Value = string.IsNullOrWhiteSpace(filter.ColumnBy) ? "Product" : filter.ColumnBy.Trim() },
                    new SqlParameter("@UnitType", SqlDbType.NVarChar, 20) { Value = string.IsNullOrWhiteSpace(filter.UnitType) ? "SalesUnit" : filter.UnitType.Trim() },
                    new SqlParameter("@OfficeList", SqlDbType.NVarChar, -1) { Value = ToDbNullableString(filter.OfficeList) },
                    new SqlParameter("@POGroups", SqlDbType.NVarChar, 500) { Value = ToDbNullableString(filter.POGroups) },
                    new SqlParameter("@ProductList", SqlDbType.NVarChar, -1) { Value = ToDbNullableString(filter.ProductList) },
                    new SqlParameter("@SearchText", SqlDbType.NVarChar, 200) { Value = ToDbNullableString(filter.SearchText) },
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber },
                    new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize },
                    new SqlParameter("@IsExport", SqlDbType.Bit) { Value = filter.IsExport }
                };

                DataSet? ds = db.GetDataSet("dbo.sp_POSalesAnalysisReport_GetList", parameters, true);
                db.SqlConnectionClose();

                if (ds == null || ds.Tables.Count == 0)
                    return result;

                // Table 0: Dynamic product columns & column totals
                var productNames = new List<string>();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    string prodName = ReadString(row, "ProductName");
                    if (string.IsNullOrEmpty(prodName)) continue;

                    productNames.Add(prodName);
                    result.ProductColumns.Add(new POSalesAnalysisReportProductColumnDao
                    {
                        ProductName = prodName,
                        ProductCode = ReadString(row, "ProductCode"),
                        ColumnTotalQty = ReadDecimal(row, "ColumnTotalQty"),
                        ColumnTotalValue = ReadDecimal(row, "ColumnTotalValue"),
                        ColumnTotalOC = ReadInt(row, "ColumnTotalOC"),
                        ColumnTotalEC = ReadInt(row, "ColumnTotalEC")
                    });
                }

                // Table 1: Paged PO rows
                var rowByKey = new Dictionary<string, POSalesAnalysisReportRowDao>(StringComparer.OrdinalIgnoreCase);
                if (ds.Tables.Count > 1)
                {
                    DataTable dtRows = ds.Tables[1];
                    if (dtRows.Rows.Count > 0 && dtRows.Columns.Contains("TotalCount") && dtRows.Rows[0]["TotalCount"] != DBNull.Value)
                    {
                        result.TotalCount = Convert.ToInt32(dtRows.Rows[0]["TotalCount"]);
                    }

                    foreach (DataRow row in dtRows.Rows)
                    {
                        string rowDim = ReadString(row, "RowDim");
                        string poId = ReadString(row, "ProgramOfficerID");
                        string poKey = rowDim + "|" + poId;

                        var rowDao = new POSalesAnalysisReportRowDao
                        {
                            SL = row.Table.Columns.Contains("SL") && row["SL"] != DBNull.Value ? Convert.ToInt64(row["SL"]) : 0,
                            RowDim = rowDim,
                            ProgramOfficerId = poId,
                            POName = ReadString(row, "POName"),
                            RowTotalQty = ReadDecimal(row, "RowTotalQty"),
                            RowTotalValue = ReadDecimal(row, "RowTotalValue"),
                            RowTotalOC = ReadInt(row, "RowTotalOC"),
                            RowTotalEC = ReadInt(row, "RowTotalEC")
                        };

                        foreach (string prodName in productNames)
                        {
                            rowDao.Quantities[prodName] = 0m;
                            rowDao.Values[prodName] = 0m;
                            rowDao.OCs[prodName] = 0;
                            rowDao.ECs[prodName] = 0;
                        }

                        result.Rows.Add(rowDao);
                        if (!rowByKey.ContainsKey(poKey))
                        {
                            rowByKey[poKey] = rowDao;
                        }
                    }
                }

                // Table 2: Cell metrics for Paged rows
                if (ds.Tables.Count > 2)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        string rowDim = ReadString(row, "RowDim");
                        string poId = ReadString(row, "ProgramOfficerID");
                        string prodName = ReadString(row, "ProductName");
                        if (string.IsNullOrEmpty(poId) || string.IsNullOrEmpty(prodName)) continue;

                        string poKey = rowDim + "|" + poId;
                        if (rowByKey.TryGetValue(poKey, out var rowDao))
                        {
                            rowDao.Quantities[prodName] = ReadDecimal(row, "TotalQty");
                            rowDao.Values[prodName] = ReadDecimal(row, "TotalValue");
                            rowDao.OCs[prodName] = ReadInt(row, "TotalOC");
                            rowDao.ECs[prodName] = ReadInt(row, "TotalEC");
                        }
                    }
                }

                // Table 3: Grand Summary
                if (ds.Tables.Count > 3 && ds.Tables[3].Rows.Count > 0)
                {
                    DataRow sumRow = ds.Tables[3].Rows[0];
                    result.GrandTotalQty = ReadDecimal(sumRow, "GrandTotalQty");
                    result.GrandTotalValue = ReadDecimal(sumRow, "GrandTotalValue");
                    result.GrandTotalOC = ReadInt(sumRow, "GrandTotalOC");
                    result.GrandTotalEC = ReadInt(sumRow, "GrandTotalEC");
                    if (result.TotalCount == 0 && sumRow.Table.Columns.Contains("TotalRows") && sumRow["TotalRows"] != DBNull.Value)
                    {
                        result.TotalCount = Convert.ToInt32(sumRow["TotalRows"]);
                    }
                }

                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static object ToDbNullableString(string? input)
        {
            return string.IsNullOrWhiteSpace(input) ? DBNull.Value : (object)input.Trim();
        }

        private static string ReadString(DataRow row, string colName)
        {
            if (!row.Table.Columns.Contains(colName) || row[colName] == DBNull.Value)
                return string.Empty;
            return (row[colName].ToString() ?? string.Empty).Trim();
        }

        private static decimal ReadDecimal(DataRow row, string colName)
        {
            if (!row.Table.Columns.Contains(colName) || row[colName] == DBNull.Value)
                return 0m;
            return Convert.ToDecimal(row[colName]);
        }

        private static int ReadInt(DataRow row, string colName)
        {
            if (!row.Table.Columns.Contains(colName) || row[colName] == DBNull.Value)
                return 0;
            return Convert.ToInt32(row[colName]);
        }
    }
}
