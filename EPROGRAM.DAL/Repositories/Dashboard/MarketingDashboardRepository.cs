using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Interfaces.Dashboard;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Repositories.Dashboard
{
    public class MarketingDashboardRepository : IMarketingDashboardRepository
    {
        public MarketingOperationDashboardDataDao GetDashboardData(string? productCode, DateTime? dateFrom, DateTime? dateTo, string? salesTargetUnitMode)
        {
            var data = new MarketingOperationDashboardDataDao();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                string salesTargetSp = string.Equals(salesTargetUnitMode, "base", StringComparison.OrdinalIgnoreCase)
                    ? "sp_GET_MarketingOperation_SalesTargetAchievement_BaseUnit"
                    : "sp_GET_MarketingOperation_SalesTargetAchievement";
                DataSet? salesTargetDs = ExecuteDataSet(db, salesTargetSp, BuildDashboardParameters(productCode, dateFrom, dateTo));
                DataTable? productListTable = ExecuteDataTable(db, "sp_GeteSalesSalesProductList");
                DataTable? revenueTargetTable = ExecuteDataTable(db, "sp_GetRevenueTargetVsAchievementByProduct", BuildDashboardParameters(productCode, dateFrom, dateTo));
                DataTable? revenueSummaryTable = ExecuteDataTable(db, "sp_GET_MarketingOperation_GetRevenueSummary", BuildDashboardParameters(productCode, dateFrom, dateTo));
                DataTable? revenueGrowthTable = ExecuteDataTable(db, "sp_GET_MarketingOperation_GetRevenueGrowth", BuildDashboardParameters(productCode, dateFrom, dateTo));
                DataTable? marginGrowthTable = ExecuteDataTable(db, "sp_GET_MarketingOperation_GetMarginGrowth", BuildDashboardParameters(productCode, dateFrom, dateTo));
                DataSet? salesGrowthDs = ExecuteDataSet(db, "sp_GET_MarketingOperation_GetSalesVolumeGrowth", BuildDashboardParameters(productCode, dateFrom, dateTo));
                db.SqlConnectionClose();

                if (productListTable != null)
                {
                    foreach (DataRow row in productListTable.Rows)
                    {
                        data.Products.Add(new MarketingProductFilterDao
                        {
                            ProductCode = GetString(row, "ProductCode"),
                            ProductName = GetString(row, "ProductName")
                        });
                    }
                }

                DataTable? salesTargetTable = salesTargetDs != null ? GetSalesTargetTable(salesTargetDs) : null;
                if (salesTargetTable != null)
                {
                    foreach (DataRow row in salesTargetTable.Rows)
                    {
                        string productName = GetString(row, "ProductName");
                        string parsedUnit = ExtractTrailingUnit(productName);
                        string resolvedUnit = GetString(row, "Unit", "unit", "UOM", "Uom");
                        if (string.IsNullOrWhiteSpace(resolvedUnit))
                        {
                            resolvedUnit = parsedUnit;
                        }

                        decimal targetQty = GetDecimal(row, "TargetQty", "Target");
                        decimal actualQty = GetDecimal(row, "ActualQty", "Actual");
                        bool isBaseMode = string.Equals(salesTargetUnitMode, "base", StringComparison.OrdinalIgnoreCase);

                        data.SalesTargetAchievement.Add(new MarketingSalesTargetAchievementDao
                        {
                            ProductCode = GetString(row, "ProductCode"),
                            ProductName = productName,
                            Unit = resolvedUnit,
                            BaseUnit = isBaseMode
                                ? resolvedUnit
                                : GetString(row, "BaseUnit", "baseUnit", "BaseUOM", "BaseUOMName", "BaseUom", "baseUom", "BaseUnitName"),
                            SalesUnit = isBaseMode
                                ? GetString(row, "SalesUnit", "salesUnit", "SalesUOM", "SalesUOMName", "SalesUom", "salesUom", "SalesUnitName")
                                : resolvedUnit,
                            TargetQty = targetQty,
                            ActualQty = actualQty,
                            BaseTargetQty = isBaseMode ? targetQty : GetDecimal(row, "BaseTargetQty", "TargetQtyBase", "BaseTarget", "TargetBaseQty", "BaseQtyTarget"),
                            BaseActualQty = isBaseMode ? actualQty : GetDecimal(row, "BaseActualQty", "ActualQtyBase", "BaseActual", "ActualBaseQty", "BaseQtyActual"),
                            SalesTargetQty = isBaseMode ? GetDecimal(row, "SalesTargetQty", "TargetQtySales", "SalesTarget", "TargetSalesQty", "SalesQtyTarget") : targetQty,
                            SalesActualQty = isBaseMode ? GetDecimal(row, "SalesActualQty", "ActualQtySales", "SalesActual", "ActualSalesQty", "SalesQtyActual") : actualQty
                        });
                    }
                }

                if (revenueTargetTable != null)
                {
                    foreach (DataRow row in revenueTargetTable.Rows)
                    {
                        data.RevenueTargetAchievement.Add(new MarketingRevenueTargetAchievementDao
                        {
                            ProductCode = GetString(row, "ProductCode"),
                            ProductName = GetString(row, "ProductName", "Product"),
                            Unit = GetString(row, "Unit", "unit", "UOM", "Uom"),
                            TargetRevenue = GetDecimal(row, "TargetRevenue", "RevenueTarget", "TargetAmount", "Target"),
                            ActualRevenue = GetDecimal(row, "ActualRevenue", "RevenueAchievement", "AchievementRevenue", "AchievementAmount", "Actual")
                        });
                    }
                }

                if (revenueSummaryTable != null && revenueSummaryTable.Rows.Count > 0)
                {
                    DataRow row = revenueSummaryTable.Rows[0];
                    data.RevenueSummary = new MarketingRevenueSummaryDao
                    {
                        TargetRevenue = GetDecimal(row, "TargetRevenue", "RevenueTarget", "TargetAmount", "Target"),
                        ActualRevenue = GetDecimal(row, "ActualRevenue", "RevenueAchievement", "AchievementRevenue", "AchievementAmount", "Actual"),
                        ProviderActualRevenue = GetDecimal(row, "ProviderActualRevenue", "ProviderRevenue", "ActualProviderRevenue"),
                        NonProviderActualRevenue = GetDecimal(row, "NonProviderActualRevenue", "NonProviderRevenue", "ActualNonProviderRevenue"),
                        RemainingRevenue = GetDecimal(row, "RemainingRevenue", "Remaining", "BalanceRevenue", "Balance"),
                        AchievementPercent = GetDecimal(row, "AchievementPercent", "AchievementPercentage", "AchievementPct", "Achievement")
                    };
                }

                if (revenueGrowthTable != null)
                {
                    foreach (DataRow row in revenueGrowthTable.Rows)
                    {
                        data.RevenueGrowth.Add(new MarketingRevenueGrowthDao
                        {
                            ProductCode = GetString(row, "ProductCode"),
                            ProductName = GetString(row, "ProductName", "Product"),
                            Unit = GetString(row, "Unit", "unit", "UOM", "Uom"),
                            CurrentRevenue = GetDecimal(row, "CurrentRevenue", "Current"),
                            PreviousRevenue = GetDecimal(row, "PreviousRevenue", "Previous"),
                            RevenueGrowthPercent = GetDecimal(row, "RevenueGrowthPercent", "GrowthPercent", "Growth")
                        });
                    }
                }

                if (marginGrowthTable != null)
                {
                    foreach (DataRow row in marginGrowthTable.Rows)
                    {
                        data.MarginGrowth.Add(new MarketingMarginGrowthDao
                        {
                            ProductCode = GetString(row, "ProductCode"),
                            ProductName = GetString(row, "ProductName", "Product"),
                            CurrentRevenue = GetDecimal(row, "CurrentRevenue"),
                            CurrentQty = GetDecimal(row, "CurrentQty"),
                            PreviousRevenue = GetDecimal(row, "PreviousRevenue"),
                            PreviousQty = GetDecimal(row, "PreviousQty"),
                            CurrentMargin = GetDecimal(row, "CurrentMargin"),
                            PreviousMargin = GetDecimal(row, "PreviousMargin"),
                            MarginGrowthPercent = GetDecimal(row, "MarginGrowthPercent", "GrowthPercent", "Growth")
                        });
                    }
                }

                DataTable? salesGrowthTable = GetSalesGrowthTable(salesGrowthDs);
                if (salesGrowthTable != null)
                {
                    foreach (DataRow row in salesGrowthTable.Rows)
                    {
                        data.SalesVolumeGrowth.Add(new MarketingSalesVolumeGrowthDao
                        {
                            ProductCode = GetString(row, "ProductCode"),
                            ProductName = GetString(row, "ProductName", "Product"),
                            Unit = GetString(row, "Unit", "unit", "UOM", "Uom"),
                            CurrentQty = GetDecimal(row, "CurrentQty", "CurrentSalesQty", "CurrentSales", "Current"),
                            PreviousQty = GetDecimal(row, "PreviousQty", "PreviousSalesQty", "PreviousSales", "Previous"),
                            SalesGrowthPercent = GetDecimal(row, "SalesGrowthPercent", "SalesVolumeGrowthPercent", "GrowthPercent", "Growth")
                        });
                    }
                }

                return data;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static List<SqlParameter> BuildDashboardParameters(string? productCode, DateTime? dateFrom, DateTime? dateTo)
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@ProductCode", string.IsNullOrWhiteSpace(productCode) ? (object)DBNull.Value : productCode.Trim()),
                new SqlParameter("@DateFrom", (object?)dateFrom ?? DBNull.Value),
                new SqlParameter("@DateTo", (object?)dateTo ?? DBNull.Value)
            };
        }

        private static DataTable? ExecuteDataTable(DataAccessManager db, string procedureName, List<SqlParameter>? parameters = null)
        {
            try
            {
                return parameters == null
                    ? db.GetDataTable(procedureName)
                    : db.GetDataTable(procedureName, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception($"Stored procedure '{procedureName}' failed: {ex.Message}", ex);
            }
        }

        private static DataSet? ExecuteDataSet(DataAccessManager db, string procedureName, List<SqlParameter>? parameters = null)
        {
            try
            {
                return parameters == null
                    ? db.GetDataSet(procedureName)
                    : db.GetDataSet(procedureName, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception($"Stored procedure '{procedureName}' failed: {ex.Message}", ex);
            }
        }

        private static DataTable? GetSalesTargetTable(DataSet ds)
        {
            if (ds.Tables.Count > 1 && HasAnyColumn(ds.Tables[1], "TargetQty", "Target", "ActualQty", "Actual"))
            {
                return ds.Tables[1];
            }

            if (ds.Tables.Count > 0 && HasAnyColumn(ds.Tables[0], "TargetQty", "Target", "ActualQty", "Actual"))
            {
                return ds.Tables[0];
            }

            return null;
        }

        private static DataTable? GetSalesGrowthTable(DataSet? ds)
        {
            if (ds == null)
            {
                return null;
            }

            foreach (DataTable table in ds.Tables)
            {
                if (HasAnyColumn(table, "CurrentQty", "PreviousQty", "SalesGrowthPercent", "SalesVolumeGrowthPercent", "GrowthPercent"))
                {
                    return table;
                }
            }

            return null;
        }

        private static bool HasAnyColumn(DataTable table, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (table.Columns.Contains(columnName))
                {
                    return true;
                }
            }

            return false;
        }

        private static string GetString(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToString(row[columnName]) ?? string.Empty
                : string.Empty;
        }

        private static string GetString(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return Convert.ToString(row[columnName]) ?? string.Empty;
                }
            }

            return string.Empty;
        }

        private static decimal GetDecimal(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToDecimal(row[columnName])
                : 0;
        }

        private static decimal GetDecimal(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return Convert.ToDecimal(row[columnName]);
                }
            }

            return 0;
        }

        private static string ExtractTrailingUnit(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                return string.Empty;
            }

            Match match = Regex.Match(productName, @"\(([^()]+)\)\s*$");
            return match.Success ? match.Groups[1].Value.Trim() : string.Empty;
        }
    }
}
