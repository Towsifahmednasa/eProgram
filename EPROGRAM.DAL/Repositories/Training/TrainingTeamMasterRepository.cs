using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Training;

namespace EPROGRAM.DAL.Repositories.Training
{
    public class TrainingTeamMasterRepository
    {
        public int SaveWithMembers(TrainingTeamMasterDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.TrainingTeamMasterId == 0;
                var detailRepo = new TrainingTeamDetailRepository();
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.TrainingTeamMasterId = Insert(model, db);
                    if (model.TrainingTeamMasterId <= 0)
                        throw new InvalidOperationException("Failed to create training team.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = Update(model, db);
                    
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                foreach (var member in model.Members ?? new List<TrainingTeamDetailDao>())
                {
                    member.TrainingTeamMasterId = model.TrainingTeamMasterId;
                    detailRepo.Insert(member, db);
                }

                db.SqlConnectionClose();
                return model.TrainingTeamMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingTeamMasterDao> GetAll()
        {
            var list = new List<TrainingTeamMasterDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable2("sp_TrainingTeamMaster_GetAll", null);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRow(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public TrainingTeamMasterDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingTeamMasterId", id)
                };

                DataTable? dt = db.GetDataTable("sp_TrainingTeamMaster_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(TrainingTeamMasterDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = Insert(entity, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(TrainingTeamMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingName", entity.TrainingName),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingTeamMaster_Insert", param);
        }

        public bool Update(TrainingTeamMasterDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
           
            try
            {
                bool ok = Update(entity, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(TrainingTeamMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTeamMasterId", entity.TrainingTeamMasterId),
                new SqlParameter("@TrainingName", entity.TrainingName),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_TrainingTeamMaster_Update", param);
        }

        public bool IsNameExists(string name, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingName", (object?)name ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_TrainingTeamMaster_IsNameExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool HasTraining(int trainingTeamMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingTeamMasterId", trainingTeamMasterId)
                };

                DataTable? dt = db.GetDataTable("sp_TrainingTeamMaster_HasTraining", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int count = Convert.ToInt32(dt.Rows[0]["HasTraining"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private TrainingTeamMasterDao MapRow(DataRow row)
        {
            return new TrainingTeamMasterDao
            {
                TrainingTeamMasterId = row.Field<int>("TrainingTeamMasterId"),
                TrainingName = row.Field<string>("TrainingName") ?? string.Empty,
                IsActive = row.Table.Columns.Contains("IsActive")
                    ? row.Field<bool?>("IsActive") ?? true
                    : true,
                HasTraining = row.Table.Columns.Contains("HasTraining")
                    ? row.Field<int?>("HasTraining") == 1
                    : false,
                EntryBy = row.Table.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,
                EntryDateTime = row.Table.Columns.Contains("EntryDateTime")
                    ? row.Field<DateTime?>("EntryDateTime")
                    : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime")
                    ? row.Field<DateTime?>("UpdateDateTime")
                    : null,
                MemberCount = row.Table.Columns.Contains("MemberCount")
                    ? row.Field<int>("MemberCount")
                    : 0
            };
        }
    }
}
