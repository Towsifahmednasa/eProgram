using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.Json;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ChecklistProvider;

namespace EPROGRAM.DAL.Repositories.ChecklistProvider
{
    public class ChecklistProviderRepository
    {
        public List<ChecklistProviderDao> GetProviderList(int userId)
        {
            var providers = new List<ChecklistProviderDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dataTable = db.GetDataTable("sp_GET_ProviderListforCheckList", parameters);
                db.SqlConnectionClose();

                if (dataTable == null) return providers;

                foreach (DataRow row in dataTable.Rows)
                    providers.Add(MapProvider(row));

                return providers;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public ChecklistProviderSubmissionScreenDao GetSubmissionScreenData(
            ChecklistProviderDao provider,
            int userId)
        {
            var screen = new ChecklistProviderSubmissionScreenDao { Provider = provider };
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@ProgramId", provider.ProgramId)
                };

                DataSet? dataSet = db.GetDataSet("sp_GET_CheckList_GetAssignmentScreenData", parameters);
                db.SqlConnectionClose();
                if (dataSet == null || dataSet.Tables.Count == 0) return screen;

                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    screen.ChecklistSets.Add(new ChecklistProviderSetDao
                    {
                        AssignmentId = GetInt(row, "AssignmentId"),
                        ProgramId = GetInt(row, "ProgramId"),
                        SetId = GetInt(row, "SetId"),
                        SetCode = GetString(row, "SetCode"),
                        SetName = GetString(row, "SetName")
                    });
                }

                var questions = new List<ChecklistProviderQuestionDao>();
                if (dataSet.Tables.Count > 1)
                {
                    foreach (DataRow row in dataSet.Tables[1].Rows)
                    {
                        questions.Add(new ChecklistProviderQuestionDao
                        {
                            SetQuestionId = GetInt(row, "SetQuestionId"),
                            SetId = GetInt(row, "SetId"),
                            QuestionId = GetInt(row, "QuestionId"),
                            SortOrder = GetInt(row, "SortOrder"),
                            QuestionTitle = GetString(row, "QuestionTitle"),
                            QuestionDescription = GetString(row, "QuestionDescription"),
                            AnswerGroupType = GetString(row, "AnswerGroupType"),
                            QuestionTitleNorm = GetString(row, "QuestionTitle_Norm"),
                            IsMandatory = GetBool(row, "IsMandatory"),
                            IsFileUpload = GetBool(row, "IsFileUpload")
                        });
                    }
                }

                var options = new List<ChecklistProviderQuestionOptionDao>();
                if (dataSet.Tables.Count > 2)
                {
                    foreach (DataRow row in dataSet.Tables[2].Rows)
                    {
                        options.Add(new ChecklistProviderQuestionOptionDao
                        {
                            QuestionOptionId = GetInt(row, "QuestionOptionId"),
                            QuestionId = GetInt(row, "QuestionId"),
                            OptionText = GetString(row, "OptionText"),
                            SortOrder = GetInt(row, "SortOrder"),
                            IsCorrectAnswer = GetBool(row, "IsCorrectAnswer")
                        });
                    }
                }

                foreach (ChecklistProviderQuestionDao question in questions)
                {
                    question.Options = options
                        .Where(x => x.QuestionId == question.QuestionId)
                        .OrderBy(x => x.SortOrder)
                        .ThenBy(x => x.QuestionOptionId)
                        .ToList();
                }

                foreach (ChecklistProviderSetDao set in screen.ChecklistSets)
                {
                    set.Questions = questions
                        .Where(x => x.SetId == set.SetId)
                        .OrderBy(x => x.SortOrder)
                        .ThenBy(x => x.SetQuestionId)
                        .ToList();
                }

                return screen;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int SaveSubmission(
            ChecklistProviderSubmissionSaveDao model,
            ChecklistProviderDao provider,
            ChecklistProviderSetDao checklistSet,
            int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                string answersJson = JsonSerializer.Serialize(model.Answers, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@ProgramId", provider.ProgramId),
                    new SqlParameter("@ProviderId", provider.ProviderId),
                    new SqlParameter("@ProviderCode", provider.ProviderCode),
                    new SqlParameter("@AssignmentId", checklistSet.AssignmentId),
                    new SqlParameter("@SetId", checklistSet.SetId),
                    new SqlParameter("@IsDraft", model.IsDraft),
                    new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = DBNull.Value },
                    new SqlParameter("@Latitude", SqlDbType.NVarChar, 50) { Value = DBNull.Value },
                    new SqlParameter("@Longitude", SqlDbType.NVarChar, 50) { Value = DBNull.Value },
                    new SqlParameter("@SubmittedAt", SqlDbType.DateTime2) { Value = DBNull.Value },
                    new SqlParameter("@AnswersJson", SqlDbType.NVarChar, -1)
                    {
                        Value = string.IsNullOrWhiteSpace(answersJson) ? DBNull.Value : answersJson
                    }
                };

                DataTable? dataTable = db.GetDataTable("sp_POST_CheckList_SaveInfo", parameters);
                db.SqlConnectionClose();

                if (dataTable == null || dataTable.Rows.Count == 0)
                    return 0;

                return GetInt(dataTable.Rows[0], "SubmissionId");
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static ChecklistProviderDao MapProvider(DataRow row)
        {
            return new ChecklistProviderDao
            {
                ProviderId = GetInt(row, "ProviderId"),
                ProgramId = GetInt(row, "ProgramId"),
                BasicTrainingDate = GetDateTime(row, "BasicTrainingDate"),
                ProgramName = GetString(row, "ProgramName"),
                ProviderCode = GetString(row, "ProviderCode"),
                ProviderName = GetString(row, "ProviderName"),
                MobileNoNorm = GetString(row, "MobileNo_Norm"),
                NID = GetString(row, "NID"),
                Email = GetString(row, "Email"),
                NetworkId = GetNullableInt(row, "NetworkId"),
                ProviderTypeId = GetNullableInt(row, "ProviderTypeId"),
                EmpType = GetString(row, "EmpType"),
                Gender = GetString(row, "Gender"),
                DateOfBirth = GetDateTime(row, "DateOfBirth"),
                PresentAddress = GetString(row, "PresentAddress"),
                Division = GetString(row, "Division"),
                District = GetString(row, "District"),
                Upazila = GetString(row, "Upazila"),
                UnionName = GetString(row, "UnionName"),
                DivisionId = GetNullableInt(row, "DivisionId"),
                DistrictId = GetNullableInt(row, "DistrictId"),
                UpazilaId = GetNullableInt(row, "UpazilaId"),
                UnionId = GetNullableInt(row, "UnionId"),
                WardOrMarket = GetString(row, "WardOrMarket"),
                Remarks = GetString(row, "Remarks"),
                AreaOfficeName = GetString(row, "AreaOfficeName"),
                LastSubmittedAt = GetString(row, "LastSubmittedAt"),
                Outlet = GetString(row, "Outlet")
            };
        }

        private static string GetString(DataRow row, string columnName) =>
            row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToString(row[columnName]) ?? string.Empty
                : string.Empty;

        private static int GetInt(DataRow row, string columnName) =>
            GetNullableInt(row, columnName) ?? 0;

        private static int? GetNullableInt(DataRow row, string columnName) =>
            row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : null;

        private static DateTime? GetDateTime(DataRow row, string columnName) =>
            row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToDateTime(row[columnName])
                : null;

        private static bool GetBool(DataRow row, string columnName) =>
            row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                && Convert.ToBoolean(row[columnName]);
    }
}
