using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProgramWiseProviderMasterRepository
    {
        public List<ProgramWiseProviderMasterDao> GetAll()
        {
            var list = new List<ProgramWiseProviderMasterDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable2("sp_ProgramWiseProviderMaster_GetAll", null);
                db.SqlConnectionClose();

                if (dt == null) return list;https://localhost:44339/Dashboard/FieldForceDashboard#collapseMenuStep1-93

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

        public ProgramWiseProviderMasterDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramWiseProviderMasterId", id)
                };

                DataTable? dt = db.GetDataTable("sp_ProgramWiseProviderMaster_GetById", param);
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

        public ProgramWiseProviderMasterDao? GetByProgramId(int programId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", programId)
                };

                DataTable? dt = db.GetDataTable("sp_ProgramWiseProviderMaster_GetByProgramId", param);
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

        public int Insert(ProgramWiseProviderMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProgramId", entity.ProgramId),
                new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_ProgramWiseProviderMaster_Insert", param);
        }

        public bool Update(ProgramWiseProviderMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProgramWiseProviderMasterId", entity.ProgramWiseProviderMasterId),
                new SqlParameter("@ProgramId", entity.ProgramId),
                new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_ProgramWiseProviderMaster_Update", param);
        }

        private ProgramWiseProviderMasterDao MapRow(DataRow row)
        {
            return new ProgramWiseProviderMasterDao
            {
                ProgramWiseProviderMasterId = row.Table.Columns.Contains("ProgramWiseProviderMasterId")
                    ? row.Field<int>("ProgramWiseProviderMasterId")
                    : 0,
                ProgramId = row.Table.Columns.Contains("ProgramId")
                    ? row.Field<int?>("ProgramId") ?? 0
                    : 0,
                ProgramName = row.Table.Columns.Contains("ProgramName")
                    ? (row.Field<string>("ProgramName") ?? string.Empty)
                    : string.Empty,
                EntryBy = row.Table.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,
                EntryDateTime = row.Table.Columns.Contains("EntryDate")
                    ? row.Field<DateTime?>("EntryDate")
                    : row.Table.Columns.Contains("EntryDateTime")
                        ? row.Field<DateTime?>("EntryDateTime")
                        : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDate")
                    ? row.Field<DateTime?>("UpdateDate")
                    : row.Table.Columns.Contains("UpdateDateTime")
                        ? row.Field<DateTime?>("UpdateDateTime")
                        : null,
                ProviderCount = row.Table.Columns.Contains("ProviderCount")
                    ? row.Field<int>("ProviderCount")
                    : 0
            };
        }
    }
}
