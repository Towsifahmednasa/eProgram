using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.CheckList;

namespace EPROGRAM.DAL.Repositories.CheckList
{
    public class CheckListQuestionBankOptionRepository
    {
        // =========================
        // PUBLIC METHODS (Open/Close inside) - keep if needed
        // =========================

        public List<CheckListQuestionBankOptionDao> GetByQuestion(int questionId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var list = GetByQuestion(db, questionId);
                db.SqlConnectionClose(false);
                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void InsertOption(CheckListQuestionBankOptionDao entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                InsertOption(db, entity, entity.EntryBy ?? 0);
                db.SqlConnectionClose(false);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void UpdateOption(CheckListQuestionBankOptionDao entity, int currentUserId)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                UpdateOption(db, entity, currentUserId);
                db.SqlConnectionClose(false);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void SoftDeleteOption(int optionId, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                SoftDeleteOption(db, optionId, currentUserId);
                db.SqlConnectionClose(false);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void SoftDeleteByQuestion(int questionId, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                SoftDeleteByQuestion(db, questionId, currentUserId);
                db.SqlConnectionClose(false);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void UpsertOptions(int questionId, List<CheckListQuestionBankOptionDao>? incoming, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                UpsertOptions(db, questionId, incoming, currentUserId);
                db.SqlConnectionClose(false);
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

        public List<CheckListQuestionBankOptionDao> GetByQuestion(DataAccessManager db, int questionId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            var list = new List<CheckListQuestionBankOptionDao>();

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionId", questionId)
            };

            DataTable? dt = db.GetDataTable("sp_CheckList_QuestionBankOption_GetByQuestion", param);
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
                list.Add(MapRow(row));

            return list;
        }

        public void InsertOption(DataAccessManager db, CheckListQuestionBankOptionDao entity, int currentUserId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionId", entity.QuestionId),
                new SqlParameter("@OptionText", (entity.OptionText ?? string.Empty).Trim()),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@SortOrder", (object?)entity.SortOrder ?? DBNull.Value),
                new SqlParameter("@EntryBy", currentUserId)
            };

            db.SaveData("sp_CheckList_QuestionBankOption_Insert", param);
        }

        public void UpdateOption(DataAccessManager db, CheckListQuestionBankOptionDao entity, int currentUserId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionOptionId", entity.QuestionOptionId),
                new SqlParameter("@QuestionId", entity.QuestionId),
                new SqlParameter("@OptionText", (entity.OptionText ?? string.Empty).Trim()),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@SortOrder", (object?)entity.SortOrder ?? DBNull.Value),
                new SqlParameter("@UpdateBy", currentUserId)
            };

            db.SaveData("sp_CheckList_QuestionBankOption_Update", param);
        }

        public void SoftDeleteOption(DataAccessManager db, int optionId, int currentUserId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionOptionId", optionId),
                new SqlParameter("@UpdateBy", currentUserId)
            };

            db.SaveData("sp_CheckList_QuestionBankOption_SoftDelete", param);
        }

        public void SoftDeleteByQuestion(DataAccessManager db, int questionId, int currentUserId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            var param = new List<SqlParameter>
            {
                new SqlParameter("@QuestionId", questionId),
                new SqlParameter("@UpdateBy", currentUserId)
            };

            db.SaveData("sp_CheckList_QuestionBankOption_SoftDeleteByQuestion", param);
        }

        public void UpsertOptions(DataAccessManager db, int questionId, List<CheckListQuestionBankOptionDao>? incoming, int currentUserId)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            incoming ??= new List<CheckListQuestionBankOptionDao>();

            var cleanIncoming = incoming
                .Where(x => !string.IsNullOrWhiteSpace(x.OptionText))
                .Select(x =>
                {
                    x.OptionText = (x.OptionText ?? "").Trim();
                    return x;
                })
                .ToList();

            // existing in same tx
            var existing = GetByQuestion(db, questionId);
            var existingById = existing
                .Where(x => x.QuestionOptionId > 0)
                .ToDictionary(x => x.QuestionOptionId, x => x);

            var incomingIds = new HashSet<int>(
                cleanIncoming.Where(x => x.QuestionOptionId > 0).Select(x => x.QuestionOptionId)
            );

            // 1) Soft delete removed
            foreach (var ex in existing)
            {
                if (ex.QuestionOptionId > 0 && !incomingIds.Contains(ex.QuestionOptionId))
                    SoftDeleteOption(db, ex.QuestionOptionId, currentUserId);
            }

            // 2) Update + Insert
            int sort = 1;
            foreach (var opt in cleanIncoming.OrderBy(x => x.SortOrder ?? int.MaxValue))
            {
                opt.QuestionId = questionId;

                int order = opt.SortOrder ?? 0;
                opt.SortOrder = order > 0 ? order : sort++;

                if (opt.QuestionOptionId > 0 && existingById.ContainsKey(opt.QuestionOptionId))
                {
                    UpdateOption(db, opt, currentUserId);
                }
                else
                {
                    InsertOption(db, opt, currentUserId);
                }
            }
        }

        private CheckListQuestionBankOptionDao MapRow(DataRow row)
        {
            return new CheckListQuestionBankOptionDao
            {
                QuestionOptionId = row.Field<int>("QuestionOptionId"),
                QuestionId = row.Field<int>("QuestionId"),
                OptionText = row.Field<string>("OptionText") ?? string.Empty,
                IsActive = row.Field<bool>("IsActive"),
                SortOrder = row.Field<int?>("SortOrder"),
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDateTime = row.Field<DateTime>("EntryDateTime"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null
            };
        }
    }
}
