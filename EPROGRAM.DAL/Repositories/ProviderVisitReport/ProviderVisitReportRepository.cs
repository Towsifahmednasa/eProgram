using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Interfaces.ProviderVisitReport;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ChecklistResponse;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.ProviderVisitReport;

namespace EPROGRAM.DAL.Repositories.ProviderVisitReport
{
    public class ProviderVisitReportRepository : IProviderVisitReportRepository
    {
        public List<Dictionary<string, object?>> GetReportList(ProviderVisitReportFilterDao filter, int? loginUserId)
        {
            var list = new List<Dictionary<string, object?>>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value),
                    new SqlParameter("@VisitType", string.IsNullOrWhiteSpace(filter.VisitType) ? "AllVisit" : filter.VisitType),
                    new SqlParameter("@ProgramId", (object?)filter.ProgramId ?? DBNull.Value),
                    new SqlParameter("@SetId", (object?)filter.SetId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)filter.DivisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)filter.RegionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)filter.AreaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)filter.DivisionId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)filter.DistrictId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)filter.ThanaId ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)filter.UserId ?? DBNull.Value),
                    new SqlParameter("@SearchText", string.IsNullOrWhiteSpace(filter.SearchText) ? DBNull.Value : filter.SearchText.Trim()),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@PageNo", filter.PageNo <= 0 ? 1 : filter.PageNo),
                    new SqlParameter("@PageSize", filter.PageSize),
                    new SqlParameter("@IsExport", filter.IsExport ? 1 : 0)
                };

                DataSet? ds = db.GetDataSet("dbo.sp_ProviderVisitReport_GetList", parameters);
                db.SqlConnectionClose();

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return list;

                DataTable metaDt = ds.Tables[0];
                DataTable? ansDt = ds.Tables.Count > 1 ? ds.Tables[1] : null;

                var orderedQuestionCols = new List<string>();
                var seenQuestionCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                if (ansDt != null && ansDt.Columns.Contains("QuestionTitle"))
                {
                    foreach (DataRow aRow in ansDt.Rows)
                    {
                        string qTitle = aRow["QuestionTitle"] == DBNull.Value
                            ? string.Empty
                            : (Convert.ToString(aRow["QuestionTitle"]) ?? string.Empty).Trim();

                        if (!string.IsNullOrEmpty(qTitle) && seenQuestionCols.Add(qTitle))
                        {
                            orderedQuestionCols.Add(qTitle);
                        }
                    }
                }

                var rowLookup = new Dictionary<int, Dictionary<string, object?>>();

                foreach (DataRow row in metaDt.Rows)
                {
                    var map = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                    foreach (DataColumn col in metaDt.Columns)
                    {
                        object? value = row[col];
                        map[col.ColumnName] = value == DBNull.Value ? null : value;
                    }

                    foreach (string qCol in orderedQuestionCols)
                    {
                        map[qCol] = null;
                    }

                    list.Add(map);

                    if (metaDt.Columns.Contains("SubmissionId") && row["SubmissionId"] != DBNull.Value)
                    {
                        int subId = Convert.ToInt32(row["SubmissionId"]);
                        rowLookup[subId] = map;
                    }
                }

                if (ansDt != null &&
                    ansDt.Columns.Contains("SubmissionId") &&
                    ansDt.Columns.Contains("QuestionTitle") &&
                    ansDt.Columns.Contains("AnswerVal"))
                {
                    foreach (DataRow aRow in ansDt.Rows)
                    {
                        if (aRow["SubmissionId"] == DBNull.Value)
                            continue;

                        int subId = Convert.ToInt32(aRow["SubmissionId"]);
                        if (!rowLookup.TryGetValue(subId, out var targetRow))
                            continue;

                        string qTitle = aRow["QuestionTitle"] == DBNull.Value
                            ? string.Empty
                            : (Convert.ToString(aRow["QuestionTitle"]) ?? string.Empty).Trim();

                        if (string.IsNullOrEmpty(qTitle))
                            continue;

                        object? ansVal = aRow["AnswerVal"] == DBNull.Value ? null : aRow["AnswerVal"];
                        if (ansVal != null)
                        {
                            targetRow[qTitle] = ansVal;
                        }
                    }
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProviderVisitSetQuestionDao> GetSetQuestions(int? setId)
        {
            var list = new List<ProviderVisitSetQuestionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", (object?)setId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("dbo.sp_ProviderVisitReport_GetSetQuestions", parameters);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderVisitSetQuestionDao
                    {
                        SetId = row.Table.Columns.Contains("SetId") && row["SetId"] != DBNull.Value ? Convert.ToInt32(row["SetId"]) : 0,
                        SortOrder = row.Table.Columns.Contains("SortOrder") && row["SortOrder"] != DBNull.Value ? Convert.ToInt32(row["SortOrder"]) : 0,
                        QACol = row.Table.Columns.Contains("QACol") && row["QACol"] != DBNull.Value ? Convert.ToString(row["QACol"]) ?? string.Empty : string.Empty,
                        QuestionTitle = row.Table.Columns.Contains("QuestionTitle") && row["QuestionTitle"] != DBNull.Value ? Convert.ToString(row["QuestionTitle"]) ?? string.Empty : string.Empty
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

        public List<ProgramDDLDao> GetPrograms()
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTableByQuery("SELECT ProgramId, ProgramName FROM dbo.tbl_PM_Program WHERE IsActive = 1 ORDER BY ProgramName", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null) return list;
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = Convert.ToInt32(row["ProgramId"]),
                        ProgramName = Convert.ToString(row["ProgramName"]) ?? string.Empty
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

        public List<ChecklistSetDDLDao> GetSets(int? programId)
        {
            var list = new List<ChecklistSetDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                string sql = @"
                    SELECT DISTINCT S.SetId, S.SetName 
                    FROM dbo.tbl_CheckList_Set S WITH (NOLOCK)
                    LEFT JOIN dbo.tbl_CheckList_Assignment A WITH (NOLOCK) ON S.SetId = A.SetId
                    WHERE S.IsActive = 1
                      AND (@ProgramId IS NULL OR A.ProgramId = @ProgramId)
                    ORDER BY S.SetName";

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTableByQuery(sql, parameters);
                db.SqlConnectionClose();

                if (dt == null) return list;
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ChecklistSetDDLDao
                    {
                        SetId = Convert.ToInt32(row["SetId"]),
                        SetName = Convert.ToString(row["SetName"]) ?? string.Empty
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

        public List<AuthUserDao> GetUsers(int? programId, int? areaOfficeId, int? loginUserId)
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_GetProgramWiseUserDropdown", parameters);
                db.SqlConnectionClose();

                if (dt == null) return list;
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = Convert.ToInt32(row["UserId"]),
                        UserName = Convert.ToString(row["UserName"]) ?? string.Empty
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
    }
}
