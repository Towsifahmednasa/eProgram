using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.CheckList;

namespace EPROGRAM.DAL.Repositories.CheckList
{
    public class CheckListSetRepository
    {
        private string DB = DataBase.CSTL_ERP_DB;

        // ----------------------------------------------------
        // 1) LIST (with filters: OnlyActive, OnlyLatest)
        // ----------------------------------------------------
        public List<CheckListSetDao> GetAll(bool onlyActive, bool onlyLatest)
        {
            var list = new List<CheckListSetDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive),
                    new SqlParameter("@OnlyLatest", onlyLatest)
                };

                DataTable? dt = db.GetDataTable("sp_CheckList_Set_GetAll", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapHeader(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 2) GET HEADER ONLY (by SetId)
        // ----------------------------------------------------
        public CheckListSetDao? GetById(int setId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId)
                };

                DataTable? dt = db.GetDataTable("sp_CheckList_Set_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapHeader(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 3) GET HEADER + QUESTIONS (for Entry page)
        // ----------------------------------------------------
        public CheckListSetDao? GetByIdWithQuestions(int setId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId)
                };

                DataSet? ds = db.GetDataSet("sp_CheckList_Set_GetByIdWithQuestions", param);
                db.SqlConnectionClose();

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return null;

                var header = MapHeader(ds.Tables[0].Rows[0]);
                header.Questions = new List<CheckListSetQuestionDao>();

                if (ds.Tables.Count > 1)
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        header.Questions.Add(MapDetail(row));
                    }
                }

                header.Questions = header.Questions
                    .OrderBy(q => q.SortOrder)
                    .ToList();

                return header;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 4) DETAIL LIST ONLY (if needed separately)
        // ----------------------------------------------------
        public List<CheckListSetQuestionDao> GetQuestionsForSet(int setId)
        {
            var list = new List<CheckListSetQuestionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId)
                };

                DataTable? dt = db.GetDataTable("sp_CheckList_Set_GetQuestionsForSet", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new CheckListSetQuestionDao
                    {
                        SetQuestionId = row.Field<int>("SetQuestionId"),
                        SetId = setId,
                        QuestionId = row.Field<int>("QuestionId"),
                        QuestionTitle = row.Field<string>("QuestionTitle") ?? string.Empty,
                        SortOrder = row.Field<int>("SortOrder"),
                        IsActive = row.Field<bool>("IsActiveInSet"),
                        IsMandatory = row.Table.Columns.Contains("IsMandatory")
                            ? row.Field<bool>("IsMandatory")
                            : false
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

        // ----------------------------------------------------
        // 5) INSERT NEW VERSION (header)
        //    Used for both "new set" and "new version from old set".
        //    SP should INSERT + SELECT SCOPE_IDENTITY().
        // ----------------------------------------------------
        public int InsertVersion(CheckListSetDao entity, int currentUserId, int? sourceSetId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    // If this is a brand-new set, sourceSetId = 0
                    new SqlParameter("@SourceSetId", sourceSetId ?? 0),
                    new SqlParameter("@SetName", entity.SetName),
                    new SqlParameter("@ChangeSummary",
                        (object?)entity.ChangeSummary ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UserId", currentUserId)
                };

                int newId = db.SaveDataReturnPrimaryKey(
                    "sp_CheckList_Set_InsertVersion", param);

                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 6) UPDATE HEADER (ChangeSummary, IsActive, maybe SetName)
        //    if you allow minor edits without creating new version
        // ----------------------------------------------------
        public bool UpdateHeader(CheckListSetDao entity, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", entity.SetId),
                    new SqlParameter("@SetName", entity.SetName),
                    new SqlParameter("@ChangeSummary",
                        (object?)entity.ChangeSummary ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", currentUserId)
                };

                bool ok = db.UpdateData("sp_CheckList_Set_UpdateHeader", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 7) DELETE EXISTING DETAIL ROWS FOR A SET
        // ----------------------------------------------------
        public bool DeleteQuestionsBySet(int setId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId)
                };

                bool ok = db.UpdateData(
                    "sp_CheckList_SetQuestion_DeleteBySet", param);

                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 8) INSERT ONE QUESTION ROW INTO THE SET
        // ----------------------------------------------------
        public bool InsertQuestion(CheckListSetQuestionDao q, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId",      q.SetId),
                    new SqlParameter("@QuestionId", q.QuestionId),
                    new SqlParameter("@SortOrder",  q.SortOrder),
                    new SqlParameter("@IsActive",   q.IsActive),
                    new SqlParameter("@IsMandatory", q.IsMandatory),
                    new SqlParameter("@EntryBy",    currentUserId)
                };

                bool ok = db.UpdateData(
                    "sp_CheckList_SetQuestion_Insert", param);

                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 9) SOFT DELETE WHOLE SET (inactivate latest version)
        // ----------------------------------------------------
        public bool SoftDelete(int setId, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData(
                    "sp_CheckList_Set_SoftDelete", param);

                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // 10) DUPLICATE CHECK (like IsTitleExists)
        // ----------------------------------------------------
        public bool IsSetNameExists(string setName, int excludeSetId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetName", (object?)setName ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeSetId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_CheckList_Set_IsNameExists", param);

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

        public bool HasSubmission(int setId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId)
                };

                DataTable? dt = db.GetDataTable("sp_CheckList_Set_HasSubmission", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                if (dt.Columns.Contains("HasSubmission"))
                    return Convert.ToInt32(dt.Rows[0]["HasSubmission"]) > 0;

                return false;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        #region Mappers

        private CheckListSetDao MapHeader(DataRow row)
        {
            return new CheckListSetDao
            {
                SetId = row.Field<int>("SetId"),
                SetCode = row.Field<string>("SetCode") ?? string.Empty,
                SetName = row.Field<string>("SetName") ?? string.Empty,
                VersionNo = row.Field<int>("VersionNo"),
                IsLatest = row.Field<bool>("IsLatest"),
                IsActive = row.Field<bool>("IsActive"),
                ChangeSummary = row.Table.Columns.Contains("ChangeSummary")
                                ? row["ChangeSummary"] as string
                                : null,
                EntryBy = row.Table.Columns.Contains("EntryBy")
                            ? row.Field<int?>("EntryBy")
                            : null,
                EntryDateTime = row.Field<DateTime>("EntryDateTime"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                            ? row.Field<int?>("UpdateBy")
                            : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime")
                            ? row.Field<DateTime?>("UpdateDateTime")
                            : null
            };
        }

        private CheckListSetQuestionDao MapDetail(DataRow row)
        {
            return new CheckListSetQuestionDao
            {
                SetQuestionId = row.Field<int>("SetQuestionId"),
                SetId = row.Field<int>("SetId"),
                QuestionId = row.Field<int>("QuestionId"),
                QuestionTitle = row.Field<string>("QuestionTitle") ?? string.Empty,
                SortOrder = row.Field<int>("SortOrder"),
                IsActive = row.Field<bool>("IsActive"),
                IsMandatory = row.Table.Columns.Contains("IsMandatory")
                    ? row.Field<bool>("IsMandatory")
                    : false
            };
        }

        #endregion
    }
}
