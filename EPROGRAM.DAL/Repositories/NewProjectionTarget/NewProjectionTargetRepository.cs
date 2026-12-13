using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAL.Repositories.ProjectionTarget;
using EPROGRAM.DAO.Entities.NewProjectionTarget;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.ProjectionTarget;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace EPROGRAM.DAL.Repositories.NewProjectionTarget
{
    public class NewProjectionTargetRepository
    {
        private readonly ProjectionTargetRepository _projectionRepo = new();
        private readonly AreaOfficeRepository _areaOfficeRepo = new();

        public List<FinancialYearDDLDao> GetFinancialYearDDL()
        {
            return _projectionRepo.GetFinancialYearDDL();
        }

        public List<ProjectionProductDDLDao> GetProductDDL()
        {
            return _projectionRepo.GetProductDDL();
        }

        public List<AreaOfficeDao> GetAreaOfficeDDL()
        {
            return _areaOfficeRepo.GetDropdown();
        }

        public List<NewProjectionTargetListDao> GetAll()
        {
            var list = new List<NewProjectionTargetListDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_NewProjectionTarget_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                var financialYears = GetFinancialYearDDL().ToDictionary(x => x.FinancialYearId, x => x.FinancialYearName);
                var areaOffices = GetAreaOfficeDDL().ToDictionary(x => x.AreaOfficeId, x => x.AreaOfficeName);

                foreach (DataRow r in dt.Rows)
                {
                    int financialYearId = GetInt(r, "FinancialYearId");
                    int areaOfficeId = GetInt(r, "AreaOfficeId");
                    string areaOfficeName = areaOffices.TryGetValue(areaOfficeId, out var aoName) ? aoName : string.Empty;

                    list.Add(new NewProjectionTargetListDao
                    {
                        ProjectionTargetMasterId = GetInt(r, "ProjectionTargetMasterId"),
                        FinancialYearId = financialYearId,
                        FinancialYearName = financialYears.TryGetValue(financialYearId, out var fyName) ? fyName : financialYearId.ToString(),
                        AreaOfficeId = areaOfficeId,
                        AreaOfficeName = areaOfficeName,
                        ProductId = GetInt(r, "ProductId"),
                        ProductCode = GetString(r, "ProductCode"),
                        ProductName = GetString(r, "ProductName"),
                        BaseUnit = GetString(r, "BaseUnit"),
                        UnitPriceTP = GetDecimal(r, "UnitPriceTP"),
                        UnitPrice = GetDecimal(r, "UnitPriceTP"),
                        Quantity = GetDecimal(r, "TargetQty"),
                        YearlyTarget = GetDecimal(r, "TargetAmount"),
                        MonthName = areaOfficeName,
                        TargetQty = GetDecimal(r, "TargetQty"),
                        TargetAmount = GetDecimal(r, "TargetAmount")
                    });
                }

                return list
                    .OrderBy(x => x.FinancialYearName)
                    .ThenBy(x => x.AreaOfficeName)
                    .ThenBy(x => x.ProductName)
                    .ToList();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public NewProjectionTargetDao? GetById(int projectionTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_NewProjectionTarget_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                DataRow row = dt.Rows[0];
                int financialYearId = GetInt(row, "FinancialYearId");
                int areaOfficeId = GetInt(row, "AreaOfficeId");
                var financialYear = GetFinancialYearDDL().FirstOrDefault(x => x.FinancialYearId == financialYearId);
                var areaOffice = GetAreaOfficeDDL().FirstOrDefault(x => x.AreaOfficeId == areaOfficeId);

                return new NewProjectionTargetDao
                {
                    ProjectionTargetMasterId = GetInt(row, "ProjectionTargetMasterId"),
                    FinancialYearId = financialYearId,
                    FinancialYearName = financialYear?.FinancialYearName ?? financialYearId.ToString(),
                    FinancialYearStartDate = financialYear?.StartDate,
                    FinancialYearEndDate = financialYear?.EndDate,
                    AreaOfficeId = areaOfficeId,
                    AreaOfficeName = areaOffice?.AreaOfficeName ?? string.Empty,
                    EntryBy = GetNullableInt(row, "EntryBy"),
                    EntryDate = GetNullableDate(row, "EntryDate"),
                    UpdateBy = GetNullableInt(row, "UpdateBy"),
                    UpdateDate = GetNullableDate(row, "UpdateDate")
                };
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProjectionTargetDetailDao> GetDetails(int projectionTargetMasterId)
        {
            var list = new List<ProjectionTargetDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_NewProjectionTarget_GetDetailsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProjectionTargetDetailDao
                    {
                        ProjectionTargetDetailId = GetInt(r, "ProjectionTargetDetailId"),
                        ProjectionTargetMasterId = GetInt(r, "ProjectionTargetMasterId"),
                        ProductId = GetInt(r, "ProductId"),
                        ProductCode = GetString(r, "ProductCode"),
                        ProductName = GetString(r, "ProductName"),
                        BaseUnit = GetString(r, "BaseUnit"),
                        UnitPriceTP = GetDecimal(r, "UnitPriceTP"),
                        TargetQty = GetDecimal(r, "TargetQty"),
                        TargetAmount = GetDecimal(r, "TargetAmount")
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

        public bool IsCombinationExists(int financialYearId, int areaOfficeId, int excludeProjectionTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@FinancialYearId", financialYearId),
                    new SqlParameter("@AreaOfficeId", areaOfficeId),
                    new SqlParameter("@ExcludeProjectionTargetMasterId", excludeProjectionTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_NewProjectionTarget_IsExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return GetInt(dt.Rows[0], "ExistsCount") > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int SaveWithDetails(NewProjectionTargetDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                if (model.ProjectionTargetMasterId == 0)
                {
                    model.EntryBy = currentUserId;
                    model.ProjectionTargetMasterId = InsertMaster(model, db);
                    if (model.ProjectionTargetMasterId <= 0)
                        throw new InvalidOperationException("New projection target insert failed.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    if (!UpdateMaster(model, db))
                        throw new InvalidOperationException("New projection target update failed.");
                }

                DeleteDetails(model.ProjectionTargetMasterId, db);

                foreach (var detail in model.Details.Where(x => x.ProductId > 0 && x.TargetQty > 0))
                {
                    InsertDetail(model.ProjectionTargetMasterId, detail, db);
                }

                db.SqlConnectionClose();
                return model.ProjectionTargetMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Delete(int projectionTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId)
                };

                bool ok = db.UpdateData("sp_NewProjectionTarget_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static int InsertMaster(NewProjectionTargetDao model, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@FinancialYearId", model.FinancialYearId),
                new SqlParameter("@AreaOfficeId", model.AreaOfficeId),
                new SqlParameter("@EntryBy", (object?)model.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_NewProjectionTarget_InsertMaster", param);
        }

        private static bool UpdateMaster(NewProjectionTargetDao model, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectionTargetMasterId", model.ProjectionTargetMasterId),
                new SqlParameter("@FinancialYearId", model.FinancialYearId),
                new SqlParameter("@AreaOfficeId", model.AreaOfficeId),
                new SqlParameter("@UpdateBy", (object?)model.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_NewProjectionTarget_UpdateMaster", param);
        }

        private static bool DeleteDetails(int projectionTargetMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId)
            };

            return db.UpdateData("sp_NewProjectionTarget_DeleteDetailsByMaster", param);
        }

        private static int InsertDetail(int projectionTargetMasterId, ProjectionTargetDetailDao detail, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId),
                new SqlParameter("@ProductId", detail.ProductId),
                new SqlParameter("@ProductCode", (object?)detail.ProductCode ?? DBNull.Value),
                new SqlParameter("@ProductName", (object?)detail.ProductName ?? DBNull.Value),
                new SqlParameter("@BaseUnit", (object?)detail.BaseUnit ?? DBNull.Value),
                new SqlParameter("@UnitPriceTP", detail.UnitPriceTP),
                new SqlParameter("@TargetQty", detail.TargetQty),
                new SqlParameter("@TargetAmount", detail.TargetAmount)
            };

            return db.SaveDataReturnPrimaryKey("sp_NewProjectionTarget_InsertDetail", param);
        }

        private static int GetInt(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToInt32(row[name]) : 0;
        }

        private static int? GetNullableInt(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToInt32(row[name]) : null;
        }

        private static DateTime? GetNullableDate(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToDateTime(row[name]) : null;
        }

        private static string GetString(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToString(row[name]) ?? string.Empty : string.Empty;
        }

        private static decimal GetDecimal(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToDecimal(row[name]) : 0;
        }
    }
}
