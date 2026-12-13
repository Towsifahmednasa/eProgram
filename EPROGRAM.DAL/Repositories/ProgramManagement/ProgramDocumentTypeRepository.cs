using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProgramDocumentTypeRepository
    {
        // -------------------------------------------------
        // A) Get full rows for a Program (Project)
        // -------------------------------------------------
        public List<ProgramDocumentTypeDao> GetByProgram(int programId)
        {
            var list = new List<ProgramDocumentTypeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    // SP parameter name: @ProgramId (mapped to ProjectId column)
                    new SqlParameter("@ProgramId", programId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_PM_ProgramDocumentType_GetByProgram", param);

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

        // -------------------------------------------------
        // B) Return only DocumentTypeId list for a Project
        // (used from ProgramService.GetByIdWithMappings)
        // -------------------------------------------------
        public List<int> GetIdsByProject(int projectId)
        {
            var ids = new List<int>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", projectId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_PM_ProgramDocumentType_GetByProgram", param);

                db.SqlConnectionClose();

                if (dt == null) return ids;

                foreach (DataRow row in dt.Rows)
                {
                    ids.Add(row.Field<int>("DocumentTypeId"));
                }

                return ids;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // -------------------------------------------------
        // C) Delete all mappings for a Project
        // (used from ProgramService.SaveWithMappings)
        // -------------------------------------------------
        public void DeleteByProject(int projectId)
        {
            var db = new DataAccessManager();

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", projectId)
                };

                db.DeleteData("sp_PM_ProgramDocumentType_DeleteByProgram", param);
            }
            catch
            {
                throw;
            }
        }

        public void DeleteByProject(int projectId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProgramId", projectId)
            };

            db.DeleteData("sp_PM_ProgramDocumentType_DeleteByProgram", param);
        }

        // -------------------------------------------------
        // D) Insert mapping row using DAO
        // -------------------------------------------------
        public void Insert(ProgramDocumentTypeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId",      entity.ProgramId),
                    new SqlParameter("@DocumentTypeId", entity.DocumentTypeId),
                    new SqlParameter("@IsActive",       entity.IsActive),
                    new SqlParameter("@EntryBy",
                        (object?)entity.EntryBy ?? DBNull.Value)
                };

                db.SaveData("sp_PM_ProgramDocumentType_Insert", param);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // -------------------------------------------------
        // E) Insert mapping row using simple params
        // (matches _progDocRepo.Insert(pid, id, currentUserId))
        // -------------------------------------------------
        public void Insert(int projectId, int documentTypeId, int? entryBy)
        {
            var db = new DataAccessManager();

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId",      projectId),
                    new SqlParameter("@DocumentTypeId", documentTypeId),
                    new SqlParameter("@IsActive",       1),
                    new SqlParameter("@EntryBy",
                        (object?)entryBy ?? DBNull.Value)
                };

                db.SaveData("sp_PM_ProgramDocumentType_Insert", param);
            }
            catch
            {
                throw;
            }
        }

        public void Insert(int projectId, int documentTypeId, int? entryBy, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProgramId",      projectId),
                new SqlParameter("@DocumentTypeId", documentTypeId),
                new SqlParameter("@IsActive",       1),
                new SqlParameter("@EntryBy",
                    (object?)entryBy ?? DBNull.Value)
            };

            db.SaveData("sp_PM_ProgramDocumentType_Insert", param);
        }

        // -------------------------------------------------
        // F) DataRow → DAO mapper
        // -------------------------------------------------
        private ProgramDocumentTypeDao MapRow(DataRow row)
        {
            var dt = row.Table;

            int programDocTypeId = 0;
            if (dt.Columns.Contains("ProgramDocTypeId"))
                programDocTypeId = row.Field<int>("ProgramDocTypeId");
            else if (dt.Columns.Contains("ProgramDocumentTypeId"))
                programDocTypeId = row.Field<int>("ProgramDocumentTypeId");

            int programId = 0;
            if (dt.Columns.Contains("ProgramId"))
                programId = row.Field<int>("ProgramId");
            else if (dt.Columns.Contains("ProjectId"))
                programId = row.Field<int>("ProjectId");

            return new ProgramDocumentTypeDao
            {
                ProgramDocTypeId = programDocTypeId,
                ProgramId = programId,
                DocumentTypeId = dt.Columns.Contains("DocumentTypeId")
                    ? row.Field<int>("DocumentTypeId")
                    : 0,
                IsActive = dt.Columns.Contains("IsActive")
                    ? row.Field<bool>("IsActive")
                    : true,

                EntryBy = dt.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,

                EntryDate = dt.Columns.Contains("EntryDate")
                    ? row.Field<DateTime>("EntryDate")
                    : DateTime.MinValue,

                UpdateBy = dt.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,

                UpdateDate = dt.Columns.Contains("UpdateDate")
                    ? row.Field<DateTime?>("UpdateDate")
                    : null
            };
        }
    }
}
