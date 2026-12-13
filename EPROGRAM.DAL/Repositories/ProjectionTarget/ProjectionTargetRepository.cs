using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProjectionTarget;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace EPROGRAM.DAL.Repositories.ProjectionTarget
{
    public class ProjectionTargetRepository
    {
        public List<FinancialYearDDLDao> GetFinancialYearDDL()
        {
            var list = new List<FinancialYearDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProjectionTarget_FinancialYear_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new FinancialYearDDLDao
                    {
                        FinancialYearId = r.Table.Columns.Contains("FinancialYearId") ? Convert.ToInt32(r["FinancialYearId"]) : 0,
                        FinancialYearName = r.Table.Columns.Contains("FinancialYearName") ? Convert.ToString(r["FinancialYearName"]) ?? string.Empty : string.Empty,
                        StartDate = r.Table.Columns.Contains("StartDate") ? r.Field<DateTime?>("StartDate") : null,
                        EndDate = r.Table.Columns.Contains("EndDate") ? r.Field<DateTime?>("EndDate") : null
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

        public List<ProjectionProductDDLDao> GetProductDDL()
        {
            var list = new List<ProjectionProductDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProjectionTarget_Product_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProjectionProductDDLDao
                    {
                        ProductId = r.Table.Columns.Contains("ProductId") ? Convert.ToInt32(r["ProductId"]) : 0,
                        ProductCode = r.Table.Columns.Contains("ProductCode") ? Convert.ToString(r["ProductCode"]) ?? string.Empty : string.Empty,
                        ProductName = r.Table.Columns.Contains("ProductName") ? Convert.ToString(r["ProductName"]) ?? string.Empty : string.Empty,
                        BaseUOM = GetString(r, "BaseUOM", "BaseUOMName", "BaseUom", "BaseUnit", "BaseUnitName", "UOM", "UOMName"),
                        UnitPrice = GetDecimal(r, "UnitPrice", "TPPrice")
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

        public List<ProjectionTargetListDao> GetAll()
        {
            var list = new List<ProjectionTargetListDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProjectionTarget_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProjectionTargetListDao
                    {
                        ProjectionTargetMasterId = r.Table.Columns.Contains("ProjectionTargetMasterId") ? Convert.ToInt32(r["ProjectionTargetMasterId"]) : 0,
                        FinancialYearId = r.Table.Columns.Contains("FinancialYearId") ? Convert.ToInt32(r["FinancialYearId"]) : 0,
                        FinancialYearName = r.Table.Columns.Contains("FinancialYearName") ? Convert.ToString(r["FinancialYearName"]) ?? string.Empty : string.Empty,
                        ProductId = r.Table.Columns.Contains("ProductId") ? Convert.ToInt32(r["ProductId"]) : 0,
                        ProductCode = r.Table.Columns.Contains("ProductCode") ? Convert.ToString(r["ProductCode"]) ?? string.Empty : string.Empty,
                        ProductName = r.Table.Columns.Contains("ProductName") ? Convert.ToString(r["ProductName"]) ?? string.Empty : string.Empty,
                        UnitPrice = r.Table.Columns.Contains("UnitPrice") ? Convert.ToDecimal(r["UnitPrice"]) : 0,
                        Quantity = r.Table.Columns.Contains("Quantity") ? Convert.ToDecimal(r["Quantity"]) : 0,
                        YearlyTarget = r.Table.Columns.Contains("YearlyTarget") ? Convert.ToDecimal(r["YearlyTarget"]) : 0,
                        MonthSequence = r.Table.Columns.Contains("MonthSequence") ? Convert.ToInt32(r["MonthSequence"]) : 0,
                        MonthNo = r.Table.Columns.Contains("MonthNo") ? Convert.ToInt32(r["MonthNo"]) : 0,
                        MonthName = r.Table.Columns.Contains("MonthName") ? Convert.ToString(r["MonthName"]) ?? string.Empty : string.Empty,
                        TargetQty = r.Table.Columns.Contains("TargetQty") ? Convert.ToDecimal(r["TargetQty"]) : 0,
                        TargetAmount = r.Table.Columns.Contains("TargetAmount") ? Convert.ToDecimal(r["TargetAmount"]) : 0
                    });
                }

                return list
                    .OrderBy(x => x.FinancialYearName)
                    .ThenBy(x => x.ProductCode)
                    .ThenBy(x => x.MonthSequence)
                    .ToList();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public ProjectionTargetDao? GetById(int projectionTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_ProjectionTarget_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;
                return MapMaster(dt.Rows[0]);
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

                DataTable? dt = db.GetDataTable("sp_ProjectionTarget_GetDetailsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProjectionTargetDetailDao
                    {
                        ProjectionTargetDetailId = r.Table.Columns.Contains("ProjectionTargetDetailId") ? Convert.ToInt32(r["ProjectionTargetDetailId"]) : 0,
                        ProjectionTargetMasterId = r.Table.Columns.Contains("ProjectionTargetMasterId") ? Convert.ToInt32(r["ProjectionTargetMasterId"]) : 0,
                        MonthSequence = r.Table.Columns.Contains("MonthSequence") ? Convert.ToInt32(r["MonthSequence"]) : 0,
                        MonthNo = r.Table.Columns.Contains("MonthNo") ? Convert.ToInt32(r["MonthNo"]) : 0,
                        MonthName = r.Table.Columns.Contains("MonthName") ? Convert.ToString(r["MonthName"]) ?? string.Empty : string.Empty,
                        MonthStartDate = r.Table.Columns.Contains("MonthStartDate") ? r.Field<DateTime?>("MonthStartDate") : null,
                        TargetQty = r.Table.Columns.Contains("TargetQty") ? Convert.ToDecimal(r["TargetQty"]) : 0,
                        TargetAmount = r.Table.Columns.Contains("TargetAmount") ? Convert.ToDecimal(r["TargetAmount"]) : 0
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

        public bool IsCombinationExists(int financialYearId, int productId, int excludeProjectionTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@FinancialYearId", financialYearId),
                    new SqlParameter("@ProductId", productId),
                    new SqlParameter("@ExcludeProjectionTargetMasterId", excludeProjectionTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_ProjectionTarget_IsExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int SaveWithDetails(ProjectionTargetDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.ProjectionTargetMasterId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.ProjectionTargetMasterId = InsertMaster(model, db);

                    if (model.ProjectionTargetMasterId <= 0)
                        throw new InvalidOperationException("Projection target insert failed.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = UpdateMaster(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Projection target update failed.");
                }

                DeleteDetails(model.ProjectionTargetMasterId, db);

                foreach (var d in (model.Details ?? new List<ProjectionTargetDetailDao>()).Where(x => x.MonthSequence > 0))
                {
                    InsertDetail(model.ProjectionTargetMasterId, d, db);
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

                bool ok = db.UpdateData("sp_ProjectionTarget_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private int InsertMaster(ProjectionTargetDao model, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@FinancialYearId", model.FinancialYearId),
                new SqlParameter("@FinancialYearName", (object?)model.FinancialYearName ?? DBNull.Value),
                new SqlParameter("@FinancialYearStartDate", (object?)model.FinancialYearStartDate ?? DBNull.Value),
                new SqlParameter("@FinancialYearEndDate", (object?)model.FinancialYearEndDate ?? DBNull.Value),
                new SqlParameter("@ProductId", model.ProductId),
                new SqlParameter("@ProductCode", (object?)model.ProductCode ?? DBNull.Value),
                new SqlParameter("@ProductName", (object?)model.ProductName ?? DBNull.Value),
                new SqlParameter("@UnitPrice", model.UnitPrice),
                new SqlParameter("@Quantity", model.Quantity),
                new SqlParameter("@YearlyTarget", model.YearlyTarget),
                new SqlParameter("@EntryBy", (object?)model.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_ProjectionTarget_InsertMaster", param);
        }

        private bool UpdateMaster(ProjectionTargetDao model, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectionTargetMasterId", model.ProjectionTargetMasterId),
                new SqlParameter("@FinancialYearId", model.FinancialYearId),
                new SqlParameter("@FinancialYearName", (object?)model.FinancialYearName ?? DBNull.Value),
                new SqlParameter("@FinancialYearStartDate", (object?)model.FinancialYearStartDate ?? DBNull.Value),
                new SqlParameter("@FinancialYearEndDate", (object?)model.FinancialYearEndDate ?? DBNull.Value),
                new SqlParameter("@ProductId", model.ProductId),
                new SqlParameter("@ProductCode", (object?)model.ProductCode ?? DBNull.Value),
                new SqlParameter("@ProductName", (object?)model.ProductName ?? DBNull.Value),
                new SqlParameter("@UnitPrice", model.UnitPrice),
                new SqlParameter("@Quantity", model.Quantity),
                new SqlParameter("@YearlyTarget", model.YearlyTarget),
                new SqlParameter("@UpdateBy", (object?)model.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_ProjectionTarget_UpdateMaster", param);
        }

        private bool DeleteDetails(int projectionTargetMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId)
            };

            return db.UpdateData("sp_ProjectionTarget_DeleteDetailsByMaster", param);
        }

        private int InsertDetail(int projectionTargetMasterId, ProjectionTargetDetailDao detail, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectionTargetMasterId", projectionTargetMasterId),
                new SqlParameter("@MonthSequence", detail.MonthSequence),
                new SqlParameter("@MonthNo", detail.MonthNo),
                new SqlParameter("@MonthName", (object?)detail.MonthName ?? DBNull.Value),
                new SqlParameter("@MonthStartDate", (object?)detail.MonthStartDate ?? DBNull.Value),
                new SqlParameter("@TargetQty", detail.TargetQty),
                new SqlParameter("@TargetAmount", detail.TargetAmount)
            };

            return db.SaveDataReturnPrimaryKey("sp_ProjectionTarget_InsertDetail", param);
        }

        private ProjectionTargetDao MapMaster(DataRow row)
        {
            return new ProjectionTargetDao
            {
                ProjectionTargetMasterId = row.Table.Columns.Contains("ProjectionTargetMasterId") ? Convert.ToInt32(row["ProjectionTargetMasterId"]) : 0,
                FinancialYearId = row.Table.Columns.Contains("FinancialYearId") ? Convert.ToInt32(row["FinancialYearId"]) : 0,
                FinancialYearName = row.Table.Columns.Contains("FinancialYearName") ? Convert.ToString(row["FinancialYearName"]) ?? string.Empty : string.Empty,
                FinancialYearStartDate = row.Table.Columns.Contains("FinancialYearStartDate") ? row.Field<DateTime?>("FinancialYearStartDate") : null,
                FinancialYearEndDate = row.Table.Columns.Contains("FinancialYearEndDate") ? row.Field<DateTime?>("FinancialYearEndDate") : null,
                ProductId = row.Table.Columns.Contains("ProductId") ? Convert.ToInt32(row["ProductId"]) : 0,
                ProductCode = row.Table.Columns.Contains("ProductCode") ? Convert.ToString(row["ProductCode"]) ?? string.Empty : string.Empty,
                ProductName = row.Table.Columns.Contains("ProductName") ? Convert.ToString(row["ProductName"]) ?? string.Empty : string.Empty,
                UnitPrice = row.Table.Columns.Contains("UnitPrice") ? Convert.ToDecimal(row["UnitPrice"]) : 0,
                Quantity = row.Table.Columns.Contains("Quantity") ? Convert.ToDecimal(row["Quantity"]) : 0,
                YearlyTarget = row.Table.Columns.Contains("YearlyTarget") ? Convert.ToDecimal(row["YearlyTarget"]) : 0,
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") ? row.Field<DateTime?>("EntryDate") : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null
            };
        }

        private static string GetString(DataRow row, params string[] names)
        {
            foreach (var name in names)
            {
                if (row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
                    return Convert.ToString(row[name]) ?? string.Empty;
            }

            return string.Empty;
        }

        private static decimal GetDecimal(DataRow row, params string[] names)
        {
            foreach (var name in names)
            {
                if (row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
                    return Convert.ToDecimal(row[name]);
            }

            return 0;
        }
    }
}
