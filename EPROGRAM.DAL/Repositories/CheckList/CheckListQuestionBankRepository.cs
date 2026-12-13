using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.CheckList;

namespace EPROGRAM.DAL.Repositories.CheckList
{
    public class CheckListQuestionBankRepository
    {
        // =========================
        // PUBLIC METHODS (Open/Close inside)
        // =========================

        public List<CheckListQuestionBankDao> GetAll(bool onlyActive)
        {
            var list = new List<CheckListQuestionBankDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive)
                };

                DataTable? dt = db.GetDataTable("sp_CheckList_QuestionBank_GetAll", param);
                db.SqlConnectionClose(false);

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public CheckListQuestionBankDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@QuestionId", id)
                };

                DataTable? dt = db.GetDataTable("sp_CheckList_QuestionBank_GetById", param);
                db.SqlConnectionClose(false);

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

        public int Insert(CheckListQuestionBankDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = Insert(db, entity); // use overload
                db.SqlConnectionClose(false);
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(CheckListQuestionBankDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = Update(db, entity); // use overload
                db.SqlConnectionClose(false);
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SoftDelete(int id, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = SoftDelete(db, id, userId); // use overload
                db.SqlConnectionClose(false);
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public (int UsedCount, string UsedSetNames) GetDependencySummary(int questionId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var r = GetDependencySummary(db, questionId); // use overload
                db.SqlConnectionClose(false);
                return r;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsTitleExists(string title, int excludeId)
        {
            string norm = NormalizeTitle(title);
            if (string.IsNullOrWhiteSpace(norm)) return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool exists = IsTitleExists(db, norm, excludeId); // use overload
                db.SqlConnectionClose(false);
                return exists;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // =========================
        // OVERLOAD METHODS (NO Open/Close) - for same TX
        // =========================

        public int Insert(DataAccessManager db, CheckListQuestionBankDao entity)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            entity.QuestionTitle = (entity.QuestionTitle ?? string.Empty).Trim();
            entity.QuestionDescription = string.IsNullOrWhiteSpace(entity.QuestionDescription)
                ? null
                : entity.QuestionDescription.Trim();

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionTitle", entity.QuestionTitle),
                new SqlParameter("@QuestionDescription", (object?)entity.QuestionDescription ?? DBNull.Value),
                new SqlParameter("@IsSignboard", entity.IsSignboard),
                new SqlParameter("@AnswerGroupType", entity.AnswerGroupType ?? string.Empty),
                new SqlParameter("@IsFileUpload", entity.IsFileUpload),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_CheckList_QuestionBank_Insert", param);
        }

        public bool Update(DataAccessManager db, CheckListQuestionBankDao entity)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            entity.QuestionTitle = (entity.QuestionTitle ?? string.Empty).Trim();
            entity.QuestionDescription = string.IsNullOrWhiteSpace(entity.QuestionDescription)
                ? null
                : entity.QuestionDescription.Trim();

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionId", entity.QuestionId),
                new SqlParameter("@QuestionTitle", entity.QuestionTitle),
                new SqlParameter("@QuestionDescription", (object?)entity.QuestionDescription ?? DBNull.Value),
                new SqlParameter("@IsSignboard", entity.IsSignboard),
                new SqlParameter("@AnswerGroupType", entity.AnswerGroupType ?? string.Empty),
                new SqlParameter("@IsFileUpload", entity.IsFileUpload),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_CheckList_QuestionBank_Update", param);
        }

        public bool SoftDelete(DataAccessManager db, int id, int userId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionId", id),
                new SqlParameter("@UpdateBy", userId)
            };

            return db.UpdateData("sp_CheckList_QuestionBank_SoftDelete", param);
        }

        public (int UsedCount, string UsedSetNames) GetDependencySummary(DataAccessManager db, int questionId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionId", questionId)
            };

            DataTable? dt = db.GetDataTable("sp_CheckList_QuestionBank_DependencySummary", param);

            if (dt == null || dt.Rows.Count == 0)
                return (0, string.Empty);

            int usedCount = 0;
            string usedNames = string.Empty;

            if (dt.Columns.Contains("UsedCount"))
                usedCount = Convert.ToInt32(dt.Rows[0]["UsedCount"]);

            if (dt.Columns.Contains("UsedSetNames"))
                usedNames = Convert.ToString(dt.Rows[0]["UsedSetNames"]) ?? string.Empty;

            return (usedCount, usedNames);
        }

        public bool IsTitleExists(DataAccessManager db, string title, int excludeId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            string norm = NormalizeTitle(title);
            if (string.IsNullOrWhiteSpace(norm)) return false;

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionTitle", norm),
                new SqlParameter("@ExcludeId", excludeId)
            };

            DataTable? dt = db.GetDataTable("sp_CheckList_QuestionBank_IsTitleExists", param);

            if (dt == null || dt.Rows.Count == 0)
                return false;

            if (dt.Columns.Contains("ExistsCount"))
                return Convert.ToInt32(dt.Rows[0]["ExistsCount"]) > 0;

            if (dt.Columns.Contains("IsExists"))
                return Convert.ToBoolean(dt.Rows[0]["IsExists"]);

            return Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        // =========================
        // HELPERS
        // =========================

        private static string NormalizeTitle(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var s = input.Trim();
            s = Regex.Replace(s, @"\s+", " ");
            return s.ToLowerInvariant();
        }

        private CheckListQuestionBankDao MapRow(DataRow row)
        {
            return new CheckListQuestionBankDao
            {
                QuestionId = row.Field<int>("QuestionId"),
                QuestionTitle = row.Field<string>("QuestionTitle") ?? string.Empty,
                QuestionDescription = row.Field<string?>("QuestionDescription"),
                IsSignboard = row.Table.Columns.Contains("IsSignboard")
                    && row["IsSignboard"] != DBNull.Value
                    && Convert.ToBoolean(row["IsSignboard"]),
                AnswerGroupType = row.Field<string>("AnswerGroupType") ?? string.Empty,
                IsFileUpload = row.Table.Columns.Contains("IsFileUpload")
                    && row["IsFileUpload"] != DBNull.Value
                    && Convert.ToBoolean(row["IsFileUpload"]),
                IsActive = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]),

                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row["EntryDateTime"] != DBNull.Value
                    ? Convert.ToDateTime(row["EntryDateTime"])
                    : DateTime.MinValue,

                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null
            };
        }
    }
}
