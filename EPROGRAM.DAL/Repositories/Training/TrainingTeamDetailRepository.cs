using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Training;

namespace EPROGRAM.DAL.Repositories.Training
{
    public class TrainingTeamDetailRepository
    {
        public List<TrainingTeamDetailDao> GetByMaster(int masterId)
        {
            var list = new List<TrainingTeamDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingTeamMasterId", masterId)
                };

                DataTable? dt = db.GetDataTable("sp_TrainingTeamDetail_GetByMaster", param);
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

        public void DeleteByMaster(int masterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingTeamMasterId", masterId)
                };

                db.DeleteData("sp_TrainingTeamDetail_DeleteByMaster", param);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void DeleteByMaster(int masterId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTeamMasterId", masterId)
            };

            db.DeleteData("sp_TrainingTeamDetail_DeleteByMaster", param);
        }

        public int Insert(TrainingTeamDetailDao entity)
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

        public int Insert(TrainingTeamDetailDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTeamMasterId", entity.TrainingTeamMasterId),
                new SqlParameter("@UserId", entity.UserId)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingTeamDetail_Insert", param);
        }

        public bool SaveByMaster(int masterId, IEnumerable<TrainingTeamDetailDao> members, DataAccessManager db)
        {
            var memberTable = new DataTable();
            memberTable.Columns.Add("UserId", typeof(int));

            foreach (var userId in (members ?? Enumerable.Empty<TrainingTeamDetailDao>())
                         .Select(m => m.UserId)
                         .Where(id => id > 0)
                         .Distinct())
            {
                memberTable.Rows.Add(userId);
            }

            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTeamMasterId", masterId),
                new SqlParameter("@Members", memberTable)
                {
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "dbo.IntList"
                }
            };

            return db.UpdateData("sp_TrainingTeamDetail_SaveByMaster", param);
        }

        public bool Update(TrainingTeamDetailDao entity)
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

        public bool Update(TrainingTeamDetailDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingTeamDetailId", entity.TrainingTeamDetailId),
                new SqlParameter("@TrainingTeamMasterId", entity.TrainingTeamMasterId),
                new SqlParameter("@UserId", entity.UserId)
            };

            return db.UpdateData("sp_TrainingTeamDetail_Update", param);
        }

        // Alias methods to match existing calling convention in some parts of the app.
        // Uses: sp_TrainingTeamDetail_Update (@TrainingTeamDetailId, @TrainingTeamMasterId, @UserId)
        public bool UpdateDetail(TrainingTeamDetailDao entity)
        {
            return Update(entity);
        }

        public bool UpdateDetail(TrainingTeamDetailDao entity, DataAccessManager db)
        {
            return Update(entity, db);
        }

        private TrainingTeamDetailDao MapRow(DataRow row)
        {
            return new TrainingTeamDetailDao
            {
                TrainingTeamDetailId = row.Field<int>("TrainingTeamDetailId"),
                TrainingTeamMasterId = row.Field<int>("TrainingTeamMasterId"),
                UserId = row.Field<int>("UserId")
            };
        }
    }
}
