using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAL.Repositories.ProjectionTarget;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.ProjectionTarget;
using EPROGRAM.DAO.Entities.TrainingTarget;

namespace EPROGRAM.DAL.Repositories.TrainingTarget
{
    public class TrainingTargetRepository
    {
        private readonly ProjectionTargetRepository _projectionRepo = new();
        private readonly ProviderMasterRepository _providerRepo = new();
        private readonly AreaOfficeRepository _areaOfficeRepo = new();

        public List<FinancialYearDDLDao> GetFinancialYearDDL()
        {
            return _projectionRepo.GetFinancialYearDDL();
        }

        public List<ProgramDDLDao> GetProgramDDL(int? loginUserId)
        {
            return _providerRepo.GetProgramDDL(loginUserId);
        }

        public List<AreaOfficeDao> GetAreaOfficeDDL()
        {
            return _areaOfficeRepo.GetDropdown();
        }

        public List<TrainingTargetListDao> GetAll()
        {
            var list = new List<TrainingTargetListDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_TrainingTarget_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                var financialYears = GetFinancialYearDDL().ToDictionary(x => x.FinancialYearId, x => x.FinancialYearName);
                var programs = GetProgramDDL(null).ToDictionary(x => x.ProgramId, x => x.ProgramName);

                foreach (DataRow r in dt.Rows)
                {
                    int financialYearId = GetInt(r, "FinancialYearId");
                    int programId = GetInt(r, "ProgramId");

                    list.Add(new TrainingTargetListDao
                    {
                        TrainingTargetMasterId = GetInt(r, "TrainingTargetMasterId"),
                        FinancialYearId = financialYearId,
                        FinancialYearName = financialYears.TryGetValue(financialYearId, out var fyName) ? fyName : financialYearId.ToString(),
                        ProgramId = programId,
                        ProgramName = programs.TryGetValue(programId, out var pName) ? pName : programId.ToString(),
                        TrainingType = GetString(r, "TrainingType"),
                        AreaOfficeId = GetInt(r, "AreaOfficeId"),
                        AreaOfficeName = GetString(r, "AreaOfficeName"),
                        TargetQty = GetInt(r, "TargetQty")
                    });
                }

                return list
                    .OrderBy(x => x.FinancialYearName)
                    .ThenBy(x => x.ProgramName)
                    .ThenBy(x => x.AreaOfficeName)
                    .ToList();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public TrainingTargetDao? GetById(int trainingTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingTargetMasterId", trainingTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_TrainingTarget_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                DataRow row = dt.Rows[0];
                int financialYearId = GetInt(row, "FinancialYearId");
                int programId = GetInt(row, "ProgramId");

                var financialYear = GetFinancialYearDDL().FirstOrDefault(x => x.FinancialYearId == financialYearId);
                var program = GetProgramDDL(null).FirstOrDefault(x => x.ProgramId == programId);

                return new TrainingTargetDao
                {
                    TrainingTargetMasterId = GetInt(row, "TrainingTargetMasterId"),
                    FinancialYearId = financialYearId,
                    FinancialYearName = financialYear?.FinancialYearName ?? financialYearId.ToString(),
                    FinancialYearStartDate = financialYear?.StartDate,
                    FinancialYearEndDate = financialYear?.EndDate,
                    ProgramId = programId,
                    ProgramName = program?.ProgramName ?? string.Empty,
                    TrainingType = GetString(row, "TrainingType"),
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

        public List<TrainingTargetDetailDao> GetDetails(int trainingTargetMasterId)
        {
            var list = new List<TrainingTargetDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingTargetMasterId", trainingTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_TrainingTarget_GetDetailsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingTargetDetailDao
                    {
                        TrainingTargetDetailId = GetInt(r, "TrainingTargetDetailId"),
                        TrainingTargetMasterId = GetInt(r, "TrainingTargetMasterId"),
                        AreaOfficeId = GetInt(r, "AreaOfficeId"),
                        AreaOfficeName = GetString(r, "AreaOfficeName"),
                        TargetQty = GetInt(r, "TargetQty")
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

        public bool IsCombinationExists(int financialYearId, int programId, string trainingType, int excludeTrainingTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@FinancialYearId", financialYearId),
                    new SqlParameter("@ProgramId", programId),
                    new SqlParameter("@TrainingType", trainingType),
                    new SqlParameter("@ExcludeTrainingTargetMasterId", excludeTrainingTargetMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_TrainingTarget_IsExists", param);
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

        public int SaveWithDetails(TrainingTargetDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                if (model.TrainingTargetMasterId == 0)
                {
                    model.EntryBy = currentUserId;
                    model.TrainingTargetMasterId = InsertMaster(model, db);
                    if (model.TrainingTargetMasterId <= 0)
                        throw new InvalidOperationException("Training target insert failed.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    if (!UpdateMaster(model, db))
                        throw new InvalidOperationException("Training target update failed.");
                }

                DeleteDetails(model.TrainingTargetMasterId, db);

                foreach (var detail in model.Details.Where(x => x.AreaOfficeId > 0 && x.TargetQty > 0))
                {
                    InsertDetail(model.TrainingTargetMasterId, detail, db);
                }

                db.SqlConnectionClose();
                return model.TrainingTargetMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Delete(int trainingTargetMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingTargetMasterId", trainingTargetMasterId)
                };

                bool ok = db.UpdateData("sp_TrainingTarget_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static int InsertMaster(TrainingTargetDao model, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@FinancialYearId", model.FinancialYearId),
                new SqlParameter("@ProgramId", model.ProgramId),
                new SqlParameter("@TrainingType", model.TrainingType),
                new SqlParameter("@EntryBy", (object?)model.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingTarget_InsertMaster", param);
        }

        private static bool UpdateMaster(TrainingTargetDao model, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTargetMasterId", model.TrainingTargetMasterId),
                new SqlParameter("@FinancialYearId", model.FinancialYearId),
                new SqlParameter("@ProgramId", model.ProgramId),
                new SqlParameter("@TrainingType", model.TrainingType),
                new SqlParameter("@UpdateBy", (object?)model.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_TrainingTarget_UpdateMaster", param);
        }

        private static bool DeleteDetails(int trainingTargetMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTargetMasterId", trainingTargetMasterId)
            };

            return db.UpdateData("sp_TrainingTarget_DeleteDetailsByMaster", param);
        }

        private static int InsertDetail(int trainingTargetMasterId, TrainingTargetDetailDao detail, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTargetMasterId", trainingTargetMasterId),
                new SqlParameter("@AreaOfficeId", detail.AreaOfficeId),
                new SqlParameter("@TargetQty", detail.TargetQty)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingTarget_InsertDetail", param);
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
    }
}
