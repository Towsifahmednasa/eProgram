using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Dashboard;

namespace EPROGRAM.DAL.Repositories.Dashboard
{
    public class FieldOperationDashboardRepository
    {
        public FieldOperationDashboardDataDao GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            return new FieldOperationDashboardDataDao
            {
                ProgramWiseDropoutProviderCounts = GetProgramWiseProviderCounts("sp_GetProgramWiseDropoutProviderCount_FieldForce_Dashboard", programId, fromDate, toDate),
                ProgramWiseActiveProviderCounts = GetProgramWiseProviderCounts("sp_GetProgramWiseActiveProviderCount_Dashboard", programId, fromDate, toDate, false)
            };
        }

        public List<FieldOperationProgramWiseActiveCountDao> GetProgramDropdown()
        {
            var list = new List<FieldOperationProgramWiseActiveCountDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Get_DDLProgram");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new FieldOperationProgramWiseActiveCountDao
                    {
                        ProgramId = GetInt(row, "ProgramId"),
                        ProgramName = GetString(row, "ProgramName"),
                        ProgramShortName = GetString(row, "ProgramShortName"),
                        ActiveCount = GetInt(row, "ActiveCount", "ActiveProviderCount"),
                        StartingMonthId = GetNullableInt(row, "StartingMonthId"),
                        ReportingCycleMonths = GetNullableInt(row, "ReportingCycleMonths")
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

        public List<FieldOperationPoFoDropdownDao> GetPoFoDropdown()
        {
            var list = new List<FieldOperationPoFoDropdownDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PO_FO_DDL");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new FieldOperationPoFoDropdownDao
                    {
                        UserId = GetInt(row, "UserId"),
                        UserName = GetString(row, "UserName"),
                        IsActive = GetInt(row, "IsActive"),
                        DesignationId = GetInt(row, "DesignationId"),
                        DesignationName = GetString(row, "DesignationName"),
                        ProgramId = GetInt(row, "ProgramId")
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

        private List<FieldOperationProgramWiseActiveCountDao> GetProgramWiseProviderCounts(
            string procedureName,
            int? programId,
            DateTime? fromDate,
            DateTime? toDate,
            bool includeDateParameters = true)
        {
            var list = new List<FieldOperationProgramWiseActiveCountDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = includeDateParameters
                    ? db.GetDataTable(procedureName, new List<SqlParameter>
                    {
                        new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                        new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                    })
                    : db.GetDataTable(procedureName);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int rowProgramId = GetInt(row, "ProgramId");
                    if (programId.HasValue && rowProgramId != programId.Value)
                    {
                        continue;
                    }

                    list.Add(new FieldOperationProgramWiseActiveCountDao
                    {
                        ProgramId = rowProgramId,
                        ProgramName = GetString(row, "ProgramName"),
                        ProgramShortName = GetString(row, "ProgramShortName"),
                        ActiveCount = GetInt(row, "ActiveCount", "ActiveProviderCount"),
                        StartingMonthId = GetNullableInt(row, "StartingMonthId"),
                        ReportingCycleMonths = GetNullableInt(row, "ReportingCycleMonths")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                if (includeDateParameters)
                {
                    return GetProgramWiseProviderCounts(procedureName, programId, fromDate, toDate, false);
                }

                throw;
            }
        }

        public List<FieldOperationProductTargetAchievementDao> GetProductTargetAchievement(
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            string? officerId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var list = new List<FieldOperationProductTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_FieldOperation_MarketingSalesTargetAchievement", new List<SqlParameter>
                {
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@OfficerId", SqlDbType.VarChar, 50)
                    {
                        Value = string.IsNullOrWhiteSpace(officerId)
                            ? DBNull.Value
                            : officerId.Trim()
                    }
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new FieldOperationProductTargetAchievementDao
                    {
                        ProductCode = GetString(row, "ProductCode"),
                        ProductName = GetString(row, "ProductName"),
                        Unit = GetString(row, "Unit", "unit", "UOM", "Uom", "UOMName", "UomName", "BaseUnit", "BaseUom", "BaseUOM", "BaseUnitName"),
                        TargetAmount = GetDecimal(row, "TargetAmount"),
                        AchievementAmount = GetDecimal(row, "AchievementAmount")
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

        public List<FieldOperationRevenueTargetAchievementDao> GetRevenueTargetAchievement(
            int? financialYearId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var list = new List<FieldOperationRevenueTargetAchievementDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_FieldOperation_RevenueTargetAchievement", new List<SqlParameter>
                {
                    new SqlParameter("@FinancialYearId", (object?)financialYearId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new FieldOperationRevenueTargetAchievementDao
                    {
                        Description = GetString(row, "Description"),
                        ProductCode = GetString(row, "ProductCode"),
                        ProductName = GetString(row, "ProductName"),
                        Unit = GetString(row, "Unit", "unit", "UOM", "Uom", "UOMName", "UomName", "BaseUnit", "BaseUom", "BaseUOM", "BaseUnitName"),
                        TargetQty = GetDecimal(row, "TargetQty"),
                        AchievementQty = GetDecimal(row, "AchievementQty")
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

        public List<FieldOperationProductOutletCoverageDao> GetProductWiseOutletCoverage(
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var list = new List<FieldOperationProductOutletCoverageDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_FieldOperation_ProductWiseOutletCoverage", new List<SqlParameter>
                {
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new FieldOperationProductOutletCoverageDao
                    {
                        ProductCode = GetString(row, "ProductCode"),
                        ProductName = GetString(row, "ProductName"),
                        Unit = GetString(row, "Unit", "unit", "UOM", "Uom", "UOMName", "UomName", "BaseUnit", "BaseUom", "BaseUOM", "BaseUnitName"),
                        OutletCoverage = GetInt(row, "OutletCoverage")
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

        public FieldOperationCoveredNonCoveredProviderTableDao GetCoveredNonCoveredProvider(
            int? programId,
            int? areaOfficeId,
            int? programOfficerId,
            DateTime? fromDate,
            DateTime? toDate,
            string? selectedProductKeys)
        {
            var result = new FieldOperationCoveredNonCoveredProviderTableDao();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_ProgramWisePOFOWiseCoveredAndNonCoveredProvider_Dashboard_V2", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@ProgramOfficerId", (object?)programOfficerId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@SelectedProductKeys", (object?)selectedProductKeys ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return result;
                }

                var rowMap = new Dictionary<string, FieldOperationCoveredNonCoveredProviderTableRowDao>();
                var productMap = new Dictionary<string, string>();

                foreach (DataRow row in dt.Rows)
                {
                    int userId = GetInt(row, "UserId");
                    string areaOfficeName = GetString(row, "AreaOfficeName");
                    string userName = GetString(row, "UserName");
                    string rowKey = $"{userId}|{areaOfficeName}|{userName}";

                    if (!rowMap.TryGetValue(rowKey, out FieldOperationCoveredNonCoveredProviderTableRowDao? tableRow))
                    {
                        tableRow = new FieldOperationCoveredNonCoveredProviderTableRowDao
                        {
                            UserId = userId,
                            AreaOfficeName = areaOfficeName,
                            UserName = userName,
                            TotalProviderCount = GetInt(row, "TotalProviderCount"),
                            VisitedProviderCount = GetInt(row, "VisitedProviderCount"),
                            AnyOcCount = GetInt(row, "AnyOcCount", "AnyOfFiveOcCount", "VisitedCount"),
                            VisitedOutletPercent = GetDecimal(row, "VisitedOutletPercent"),
                            NonVisitedOutletCount = GetInt(row, "NonVisitedOutletCount", "NonvisitedCount", "NonVisitedCount")
                        };
                        rowMap[rowKey] = tableRow;
                    }

                    string productKey = GetString(row, "ProductKey");
                    string productName = GetString(row, "ProductName");
                    if (string.IsNullOrWhiteSpace(productKey) || string.IsNullOrWhiteSpace(productName))
                    {
                        continue;
                    }

                    if (!productMap.ContainsKey(productKey))
                    {
                        productMap[productKey] = productName;
                    }

                    tableRow.ProductCounts[productKey] = GetInt(row, "ProductOutletCount");
                }

                result.ProductColumns = productMap
                    .OrderBy(x => x.Value)
                    .Select(x => new FieldOperationCoverageProductColumnDao
                    {
                        ProductKey = x.Key,
                        ProductName = x.Value
                    })
                    .ToList();
                result.Rows = rowMap.Values
                    .OrderBy(x => x.AreaOfficeName)
                    .ThenBy(x => x.UserName)
                    .ToList();

                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<FieldOperationCoveredNonCoveredProviderDao> GetProgramPOFOAreaWiseVisitedAndNonVisitedProvider(
            int? programId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var list = new List<FieldOperationCoveredNonCoveredProviderDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_Program_POFO_AreaWiseVisitedAndNonVisitedProvider_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new FieldOperationCoveredNonCoveredProviderDao
                    {
                        UserId = GetInt(row, "UserId"),
                        AreaOfficeName = GetString(row, "AreaOfficeName", "AreaName", "AreaOffice"),
                        UserName = GetString(row, "UserName"),
                        SingleVisitCount = GetInt(row, "SingleVisitCount"),
                        AllProvider = GetInt(row, "AllProvider"),
                        NonvisitedCount = GetInt(row, "NonvisitedCount")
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

        public List<MainDashboardVisitedNonVisitedDao> GetFcLarcVisitNonVisitAnalysis(
            DateTime? fromDate,
            DateTime? toDate)
        {
            var list = new List<MainDashboardVisitedNonVisitedDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_FieldOperation_FcLarcVisitNonVisitAnalysis_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MainDashboardVisitedNonVisitedDao
                    {
                        Label = GetString(row, "ProgramOfficerName"),
                        VisitedCount = GetInt(row, "VisitedCount"),
                        NonVisitedCount = GetInt(row, "NonVisitedCount")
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

        public FieldOperationBasicRefresherTrainingCountDao GetBasicRefresherTrainingCount(
            int? programId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var result = new FieldOperationBasicRefresherTrainingCountDao();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_BasicTrainingVsRefresherTrainingCount_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return result;
                }

                DataRow row = dt.Rows[0];
                result.BasicTrainingCount = GetInt(row, "BasicTrainingCount");
                result.RefresherTrainingCount = GetInt(row, "RefresherTrainingCount");

                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public FieldOperationMaaSamabeshSummaryDao GetMaaSamabeshSummary(
            int? areaOfficeId,
            int? financialYearId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var result = new FieldOperationMaaSamabeshSummaryDao();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_FieldOperation_MaaSamabeshSummary_Dashboard", new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FinancialYearId", (object?)financialYearId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
                });
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    return result;
                }

                DataRow row = dt.Rows[0];
                result.TotalTarget = GetDecimal(row, "TotalTarget");
                result.TotalAchievement = GetInt(row, "TotalAchievement");
                result.NumberOfParticipant = GetInt(row, "NumberOfParticipant");
                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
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

        private static int GetInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : 0;
        }

        private static int GetInt(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return Convert.ToInt32(row[columnName]);
                }
            }

            return 0;
        }

        private static int? GetNullableInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : (int?)null;
        }
    }
}
