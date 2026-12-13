using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.GoldStarReport;

namespace EPROGRAM.DAL.Repositories.GoldStarReport
{
    public class GoldStarReportRepository
    {
        public GoldStarReportFilterDropdownsDto GetFilterDropdowns()
        {
            var dto = new GoldStarReportFilterDropdownsDto();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataSet? ds = db.GetDataSet("dbo.sp_GoldStarReport_GetFilters", true);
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
                        string val = ReadString(row, "Division");
                        if (!string.IsNullOrEmpty(val)) dto.Divisions.Add(val);
                    }
                }

                if (ds.Tables.Count > 2)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        string dist = ReadString(row, "District");
                        if (!string.IsNullOrEmpty(dist))
                        {
                            dto.Districts.Add(new GoldStarDistrictItemDao
                            {
                                Division = ReadString(row, "Division"),
                                District = dist
                            });
                        }
                    }
                }

                if (ds.Tables.Count > 3)
                {
                    foreach (DataRow row in ds.Tables[3].Rows)
                    {
                        string thana = ReadString(row, "Thana");
                        if (!string.IsNullOrEmpty(thana))
                        {
                            dto.Thanas.Add(new GoldStarThanaItemDao
                            {
                                Division = ReadString(row, "Division"),
                                District = ReadString(row, "District"),
                                Thana = thana
                            });
                        }
                    }
                }

                if (ds.Tables.Count > 4)
                {
                    foreach (DataRow row in ds.Tables[4].Rows)
                    {
                        string val = ReadString(row, "Product");
                        if (!string.IsNullOrEmpty(val))
                        {
                            dto.Products.Add(val);
                            dto.ProductItems.Add(new GoldStarProductItemDao
                            {
                                Product = val,
                                ProductCode = ReadString(row, "ProductCode")
                            });
                        }
                    }
                }

                if (ds.Tables.Count > 5)
                {
                    foreach (DataRow row in ds.Tables[5].Rows)
                    {
                        string val = ReadString(row, "Value");
                        string text = ReadString(row, "Text");
                        if (!string.IsNullOrEmpty(val))
                        {
                            dto.Programs.Add(new GoldStarSelectOptionDao
                            {
                                Value = val,
                                Text = string.IsNullOrEmpty(text) ? val : text
                            });
                        }
                    }
                }

                if (ds.Tables.Count > 6)
                {
                    foreach (DataRow row in ds.Tables[6].Rows)
                    {
                        string val = ReadString(row, "Value");
                        string text = ReadString(row, "Text");
                        if (!string.IsNullOrEmpty(val))
                        {
                            dto.ProgramOfficers.Add(new GoldStarSelectOptionDao
                            {
                                Value = val,
                                Text = string.IsNullOrEmpty(text) ? val : text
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

        public GoldStarReportResultDto GetReportData(GoldStarReportFilterDao filter)
        {
            var result = new GoldStarReportResultDto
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
                    new SqlParameter("@Division", SqlDbType.NVarChar, 200) { Value = ToDbNullableString(filter.Division) },
                    new SqlParameter("@District", SqlDbType.NVarChar, 200) { Value = ToDbNullableString(filter.District) },
                    new SqlParameter("@Thana", SqlDbType.NVarChar, 200) { Value = ToDbNullableString(filter.Thana) },
                    new SqlParameter("@Office", SqlDbType.NVarChar, 200) { Value = ToDbNullableString(filter.Office) },
                    new SqlParameter("@ProgramName", SqlDbType.NVarChar, 200) { Value = ToDbNullableString(filter.ProgramName) },
                    new SqlParameter("@ProgramOfficerId", SqlDbType.NVarChar, 100) { Value = ToDbNullableString(filter.ProgramOfficerId) },
                    new SqlParameter("@ProductList", SqlDbType.NVarChar, -1) { Value = ToDbNullableString(filter.ProductList) },
                    new SqlParameter("@SalesType", SqlDbType.NVarChar, 20) { Value = string.IsNullOrWhiteSpace(filter.SalesType) ? "All" : filter.SalesType.Trim() },
                    new SqlParameter("@ReportType", SqlDbType.NVarChar, 20) { Value = string.IsNullOrWhiteSpace(filter.ReportType) ? "Summary" : filter.ReportType.Trim() },
                    new SqlParameter("@SearchText", SqlDbType.NVarChar, 200) { Value = ToDbNullableString(filter.SearchText) },
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber },
                    new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize },
                    new SqlParameter("@IsExport", SqlDbType.Bit) { Value = filter.IsExport }
                };

                DataSet? ds = db.GetDataSet("dbo.sp_GoldStarReport_GetList", parameters, true);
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
                    result.ProductColumns.Add(new GoldStarReportProductColumnDao
                    {
                        ProductName = prodName,
                        ProductCode = ReadString(row, "ProductCode"),
                        ColumnTotal = ReadDecimal(row, "ColumnTotal"),
                        ColumnTotalValue = ReadDecimal(row, "ColumnTotalValue")
                    });
                }

                // Table 1: Paged Thanas
                var rowByThana = new Dictionary<string, GoldStarReportRowDao>(StringComparer.OrdinalIgnoreCase);
                if (ds.Tables.Count > 1)
                {
                    DataTable dtThanas = ds.Tables[1];
                    if (dtThanas.Rows.Count > 0 && dtThanas.Columns.Contains("TotalCount") && dtThanas.Rows[0]["TotalCount"] != DBNull.Value)
                    {
                        result.TotalCount = Convert.ToInt32(dtThanas.Rows[0]["TotalCount"]);
                    }

                    foreach (DataRow row in dtThanas.Rows)
                    {
                        string thanaName = ReadString(row, "ThanaName");
                        var rowDao = new GoldStarReportRowDao
                        {
                            SL = row.Table.Columns.Contains("SL") && row["SL"] != DBNull.Value ? Convert.ToInt64(row["SL"]) : 0,
                            ThanaName = thanaName,
                            RowTotal = ReadDecimal(row, "RowTotal"),
                            RowTotalValue = ReadDecimal(row, "RowTotalValue")
                        };

                        foreach (string prodName in productNames)
                        {
                            rowDao.Quantities[prodName] = 0m;
                            rowDao.Values[prodName] = 0m;
                        }

                        result.Rows.Add(rowDao);
                        if (!rowByThana.ContainsKey(thanaName))
                        {
                            rowByThana[thanaName] = rowDao;
                        }
                    }
                }

                // Table 2: Cell values for Paged Thanas
                if (ds.Tables.Count > 2)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        string thanaName = ReadString(row, "ThanaName");
                        string prodName = ReadString(row, "ProductName");
                        if (string.IsNullOrEmpty(thanaName) || string.IsNullOrEmpty(prodName)) continue;

                        if (rowByThana.TryGetValue(thanaName, out var rowDao))
                        {
                            rowDao.Quantities[prodName] = ReadDecimal(row, "TotalQty");
                            rowDao.Values[prodName] = ReadDecimal(row, "TotalValue");
                        }
                    }
                }

                // Table 3: Summary
                if (ds.Tables.Count > 3 && ds.Tables[3].Rows.Count > 0)
                {
                    DataRow sumRow = ds.Tables[3].Rows[0];
                    result.GrandTotalQty = ReadDecimal(sumRow, "GrandTotalQty");
                    result.GrandTotalValue = ReadDecimal(sumRow, "GrandTotalValue");
                    if (result.TotalCount == 0 && sumRow.Table.Columns.Contains("TotalThanas") && sumRow["TotalThanas"] != DBNull.Value)
                    {
                        result.TotalCount = Convert.ToInt32(sumRow["TotalThanas"]);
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
    }
}
