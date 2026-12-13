using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ChecklistResponse;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ChecklistResponse
{
    public class ChecklistResponseRepository
    {
        public List<ChecklistResponseDao> GetProviderList(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId, int ? sessionUserId)
        {
            var list = new List<ChecklistResponseDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)sessionUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_GET_ProviderList_CheckList_Submission", param);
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

        private ChecklistResponseDao MapRow(DataRow row)
        {
            return new ChecklistResponseDao
            {
                SubmissionId = row.Table.Columns.Contains("SubmissionId")
                    ? row.Field<int>("SubmissionId")
                    : 0,
                ProviderId = row.Field<int>("ProviderId"),
                ProgramId = row.Field<int>("ProgramId"),
                ProgramName = row.Field<string>("ProgramName") ?? string.Empty,
                ProviderCode = row.Field<string>("ProviderCode") ?? string.Empty,
                ProviderName = row.Field<string>("ProviderName") ?? string.Empty,
                MobileNoNorm = row.Table.Columns.Contains("MobileNo_Norm")
                    ? row.Field<string>("MobileNo_Norm") ?? string.Empty
                    : row.Table.Columns.Contains("MobileNo")
                        ? row.Field<string>("MobileNo") ?? string.Empty
                        : string.Empty,
                NID = row.Table.Columns.Contains("NID") ? row.Field<string>("NID") ?? string.Empty : string.Empty,
                Email = row.Table.Columns.Contains("Email") ? row.Field<string>("Email") ?? string.Empty : string.Empty,
                NetworkId = row.Table.Columns.Contains("NetworkId") ? row.Field<int?>("NetworkId") : null,
                ProviderTypeId = row.Table.Columns.Contains("ProviderTypeId") ? row.Field<int?>("ProviderTypeId") : null,
                EmpType = row.Table.Columns.Contains("EmpType") ? row.Field<string>("EmpType") ?? string.Empty : string.Empty,
                Gender = row.Table.Columns.Contains("Gender") ? row.Field<string>("Gender") ?? string.Empty : string.Empty,
                PresentAddress = row.Table.Columns.Contains("PresentAddress") ? row.Field<string>("PresentAddress") ?? string.Empty : string.Empty,
                Division = row.Table.Columns.Contains("Division") ? row.Field<string>("Division") ?? string.Empty : string.Empty,
                District = row.Table.Columns.Contains("District") ? row.Field<string>("District") ?? string.Empty : string.Empty,
                Upazila = row.Table.Columns.Contains("Upazila") ? row.Field<string>("Upazila") ?? string.Empty : string.Empty,
                UnionName = row.Table.Columns.Contains("UnionName") ? row.Field<string>("UnionName") ?? string.Empty : string.Empty,
                DivisionId = row.Table.Columns.Contains("DivisionId") ? row.Field<int?>("DivisionId") : null,
                DistrictId = row.Table.Columns.Contains("DistrictId") ? row.Field<int?>("DistrictId") : null,
                UpazilaId = row.Table.Columns.Contains("UpazilaId")
                    ? row.Field<int?>("UpazilaId")
                    : (row.Table.Columns.Contains("ThanaId") ? row.Field<int?>("ThanaId") : null),
                UnionId = row.Table.Columns.Contains("UnionId") ? row.Field<int?>("UnionId") : null,
                UserName = row.Table.Columns.Contains("UserName") ? row.Field<string>("UserName") ?? string.Empty : string.Empty,
                SetName = row.Table.Columns.Contains("SetName") ? row.Field<string>("SetName") ?? string.Empty : string.Empty,
                WardOrMarket = row.Table.Columns.Contains("WardOrMarket") ? row.Field<string>("WardOrMarket") ?? string.Empty : string.Empty,
                Location = row.Table.Columns.Contains("Address") ? row.Field<string>("Address") ?? string.Empty : string.Empty,
                Latitude = row.Table.Columns.Contains("Latitude") && row["Latitude"] != DBNull.Value
                    ? Convert.ToDecimal(row["Latitude"])
                    : null,
                Longitude = row.Table.Columns.Contains("Longitude") && row["Longitude"] != DBNull.Value
                    ? Convert.ToDecimal(row["Longitude"])
                    : null,
                Remarks = row.Table.Columns.Contains("Remarks")
                    ? row.Field<string>("Remarks") ?? string.Empty
                    : row.Table.Columns.Contains("Remark")
                        ? row.Field<string>("Remark") ?? string.Empty
                        : string.Empty,
                SubmittedAt = row.Table.Columns.Contains("SubmittedAt")
                    ? row.Field<DateTime?>("SubmittedAt")
                    : null
            };
        }

        public List<ChecklistSubmissionAnswerDao> GetSubmissionWithAnswers(int? submissionId)
        {
            var list = new List<ChecklistSubmissionAnswerDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SubmissionId", (object?)submissionId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_GET_CheckListSubmissionWithAnswers", param);
                if (dt == null)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapSubmissionRow(row));
                }

                var questionIds = list
                    .Where(x => x.QuestionId.HasValue)
                    .Select(x => x.QuestionId!.Value)
                    .Distinct()
                    .ToList();

                if (questionIds.Count > 0)
                {
                    var optionParameters = new List<SqlParameter>();
                    var parameterNames = new List<string>();
                    for (int i = 0; i < questionIds.Count; i++)
                    {
                        string parameterName = "@QuestionId" + i;
                        parameterNames.Add(parameterName);
                        optionParameters.Add(new SqlParameter(parameterName, questionIds[i]));
                    }

                    string query = $@"
                        SELECT QuestionOptionId, QuestionId, OptionText, SortOrder
                        FROM dbo.tbl_CheckList_QuestionBankOption WITH (NOLOCK)
                        WHERE IsActive = 1
                          AND QuestionId IN ({string.Join(",", parameterNames)})
                        ORDER BY QuestionId, SortOrder, QuestionOptionId";

                    DataTable? optionTable = db.GetDataTableByQuery(query, optionParameters);
                    if (optionTable != null)
                    {
                        var options = optionTable.AsEnumerable().Select(row => new ChecklistSubmissionOptionDao
                        {
                            QuestionOptionId = Convert.ToInt32(row["QuestionOptionId"]),
                            QuestionId = Convert.ToInt32(row["QuestionId"]),
                            OptionText = Convert.ToString(row["OptionText"]) ?? string.Empty,
                            SortOrder = row["SortOrder"] == DBNull.Value ? 0 : Convert.ToInt32(row["SortOrder"])
                        }).ToList();

                        foreach (ChecklistSubmissionAnswerDao answer in list)
                        {
                            answer.QuestionOptions = options
                                .Where(x => x.QuestionId == answer.QuestionId)
                                .OrderBy(x => x.SortOrder)
                                .ThenBy(x => x.QuestionOptionId)
                                .ToList();
                        }
                    }
                }

                db.SqlConnectionClose();

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            return GetProgramWiseUserDropdown(programId, areaOfficeId, null);
        }

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_GetProgramWiseUserDropdown", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = row.Table.Columns.Contains("UserId") ? row.Field<int>("UserId") : 0,
                        UserName = row.Table.Columns.Contains("UserName")
                            ? (row.Field<string>("UserName") ?? string.Empty)
                            : string.Empty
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

        public List<ProgramDDLDao> GetProgramDDL(int? loginUserId)
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_PM_UserWiseProgram_DDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int>("ProgramId") : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName")
                            ? (row.Field<string>("ProgramName") ?? string.Empty)
                            : string.Empty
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

        private ChecklistSubmissionAnswerDao MapSubmissionRow(DataRow row)
        {
            return new ChecklistSubmissionAnswerDao
            {
                SubmissionId = row.Field<int>("SubmissionId"),
                UserId = row.Field<int>("UserId"),
                ProgramId = row.Field<int>("ProgramId"),
                ProviderId = row.Field<int>("ProviderId"),
                ProviderCode = row.Field<string>("ProviderCode") ?? string.Empty,
                ProviderName = row.Table.Columns.Contains("ProviderName") ? row.Field<string>("ProviderName") ?? string.Empty : string.Empty,
                AssignmentId = row.Field<int>("AssignmentId"),
                SetId = row.Field<int>("SetId"),
                IsDraft = row.Field<bool>("IsDraft"),
                SetCode = row.Field<string>("SetCode") ?? string.Empty,
                SetName = row.Field<string>("SetName") ?? string.Empty,

                AnswerId = row.Field<int?>("AnswerId"),
                QuestionId = row.Field<int?>("QuestionId"),
                SetQuestionId = row.Field<int?>("SetQuestionId"),
                AnswerType = row.Field<string>("AnswerType") ?? string.Empty,
                AnswerText = row.Field<string>("AnswerText") ?? string.Empty,
                SelectedOptionIdsJson = row.Field<string>("SelectedOptionIdsJson") ?? string.Empty,
                OptionTextsJson = row.Table.Columns.Contains("OptionTextsJson")
                    ? row.Field<string>("OptionTextsJson") ?? string.Empty
                    : string.Empty,
                ImageBase64 = row.Field<string>("ImageBase64") ?? string.Empty,
                AnswerCreatedAt = row.Field<DateTime?>("AnswerCreatedAt"),
                SortOrder = row.Field<int?>("SortOrder"),
                QuestionTitle = row.Field<string>("QuestionTitle") ?? string.Empty,
                QuestionDescription = row.Field<string>("QuestionDescription") ?? string.Empty
            };
        }
    }
}
