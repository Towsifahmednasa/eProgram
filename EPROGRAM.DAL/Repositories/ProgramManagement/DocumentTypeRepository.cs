using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class DocumentTypeRepository
    {
        // ----------------- Get all -----------------
        public List<DocumentTypeDao> GetAll(bool onlyActive)
        {
            var list = new List<DocumentTypeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive ? 1 : 0)
                };

                DataTable? dt = db.GetDataTable("sp_PM_DocumentType_GetAll", param);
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

        // ----------------- Get by Id -----------------
        public DocumentTypeDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DocumentTypeId", id)
                };

                DataTable? dt = db.GetDataTable("sp_PM_DocumentType_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ======================================================
        // Insert / Update pattern (used by DocumentTypeService)
        // ======================================================

        /// <summary>
        /// Insert new DocumentType using sp_PM_DocumentType_Save.
        /// </summary>
        public int Insert(DocumentTypeDao entity)
        {
            // Service will set EntryBy
            int userId = entity.EntryBy ?? 0;
            return SaveInternal(entity, userId);
        }

        /// <summary>
        /// Update existing DocumentType using sp_PM_DocumentType_Update.
        /// </summary>
        public bool Update(DocumentTypeDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DocumentTypeId", entity.DocumentTypeId),
                    new SqlParameter("@DocumentTypeName", entity.DocumentTypeName ?? string.Empty),
                    new SqlParameter("@DocumentTypeCode",
                        (object?)entity.DocumentTypeCode ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", entity.UpdateBy ?? (object)DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_PM_DocumentType_Update", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int affected = dt.Rows[0].Field<int>("Affected");
                return affected > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<DocumentTypeDao> GetDropdown()
        {
            var list = new List<DocumentTypeDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PM_DocumentType_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapDropdownRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        /// <summary>
        /// Internal insert helper that calls sp_PM_DocumentType_Save.
        /// It returns the new Id (from @NewId output).
        /// </summary>
        private int SaveInternal(DocumentTypeDao entity, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DocumentTypeName", entity.DocumentTypeName ?? string.Empty),
                    new SqlParameter("@DocumentTypeCode",
                        (object?)entity.DocumentTypeCode ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", userId == 0 ? (object)DBNull.Value : userId),
                };

                var outId = new SqlParameter("@NewId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                param.Add(outId);

                db.SaveData("sp_PM_DocumentType_Save", param);
                db.SqlConnectionClose();

                return (outId.Value == DBNull.Value)
                    ? 0
                    : Convert.ToInt32(outId.Value);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ======================================================
        // Duplicate checks for FluentValidation
        // (used by DocumentTypeValidator)
        // ======================================================

        public bool IsNameExists(string name, int currentId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DocumentTypeName", name),
                    new SqlParameter("@ExcludeId", currentId)
                };

                // SP should return: SELECT COUNT(*) AS Exists ...
                DataTable? dt = db.GetDataTable("sp_PM_DocumentType_IsNameExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                int exists = dt.Rows[0].Field<int>("IsExists");
                return exists > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsCodeExists(string code, int currentId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DocumentTypeCode", code),
                    new SqlParameter("@CurrentId", currentId)
                };

                // SP should return: SELECT COUNT(*) AS Exists ...
                DataTable? dt = db.GetDataTable("sp_PM_DocumentType_IsCodeExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                int exists = dt.Rows[0].Field<int>("Exists");
                return exists > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool HasActiveProgram(int documentTypeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DocumentTypeId", documentTypeId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_PM_DocumentType_HasActiveProgram", param);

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

        // ----------------- Mapper -----------------
        private DocumentTypeDao MapDropdownRow(DataRow row)
        {
            return new DocumentTypeDao
            {
                DocumentTypeId = row.Field<int>("DocumentTypeId"),
                DocumentTypeName = row.Field<string>("DocumentTypeName") ?? string.Empty
            };
        }

        private DocumentTypeDao MapRow(DataRow row)
        {
            return new DocumentTypeDao
            {
                DocumentTypeId = row.Field<int>("DocumentTypeId"),
                DocumentTypeName = row.Field<string>("DocumentTypeName") ?? string.Empty,
                DocumentTypeCode = row.Table.Columns.Contains("DocumentTypeCode")
                    ? row.Field<string?>("DocumentTypeCode")
                    : null,
                IsActive = row.Field<bool>("IsActive"),
                HasProgram = row.Table.Columns.Contains("HasProgram")
                    ? Convert.ToInt32(row["HasProgram"]) == 1
                    : false,
                HasActiveProgram = row.Table.Columns.Contains("HasActiveProgram")
                    ? Convert.ToInt32(row["HasActiveProgram"]) == 1
                    : false,
                EntryBy = row.Table.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,
                EntryDate = row.Field<DateTime>("EntryDate"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate")
                    ? row.Field<DateTime?>("UpdateDate")
                    : null
            };
        }
    }
}
