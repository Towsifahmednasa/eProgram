using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ChecklistResponse;

namespace EPROGRAM.DAL.Repositories.ChecklistResponse
{
    public class POWiseQASummaryRepository
    {
        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            return GetProgramWiseUserDropdown(programId, areaOfficeId, null);
        }

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            var users = new List<AuthUserDao>();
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

                DataTable? table = db.GetDataTable("sp_GetProgramWiseUserDropdown", parameters);
                db.SqlConnectionClose();

                if (table == null)
                    return users;

                foreach (DataRow row in table.Rows)
                {
                    users.Add(new AuthUserDao
                    {
                        UserId = row.Table.Columns.Contains("UserId") && row["UserId"] != DBNull.Value
                            ? Convert.ToInt32(row["UserId"])
                            : 0,
                        UserName = row.Table.Columns.Contains("UserName") && row["UserName"] != DBNull.Value
                            ? Convert.ToString(row["UserName"]) ?? string.Empty
                            : string.Empty
                    });
                }

                return users;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ChecklistSetDDLDao> GetSetDDL(int? programId)
        {
            var list = new List<ChecklistSetDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_CheckList_Set_DDL", parameters);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ChecklistSetDDLDao
                    {
                        SetId = row.Table.Columns.Contains("SetId") ? (row.Field<int?>("SetId") ?? 0) : 0,
                        SetName = row.Table.Columns.Contains("SetName") ? (row.Field<string>("SetName") ?? string.Empty) : string.Empty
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

        public List<Dictionary<string, object?>> GetPivotRows(
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? programId,
            int? setId,
            int? userId,
            int? sessionUserId,
            int pageNo,
            int pageSize,
            bool isExport,
            string? searchText)
        {
            var list = new List<Dictionary<string, object?>>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@SetId", (object?)setId ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)sessionUserId ?? DBNull.Value),
                    new SqlParameter("@PageNo", pageNo),
                    new SqlParameter("@PageSize", pageSize),
                    new SqlParameter("@IsExport", isExport ? 1 : 0),
                    new SqlParameter("@SearchText", (object?)searchText ?? DBNull.Value)
                };

                DataTable? dt;
                try
                {
                    dt = db.GetDataTable("sp_CheckList_Pivot_Report", param);
                }
                catch (SqlException)
                {
                    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                    dt = GetPivotRowsByQuery(
                        db,
                        fromDate,
                        toDate,
                        divisionalOfficeId,
                        regionalOfficeId,
                        areaOfficeId,
                        divisionId,
                        districtId,
                        thanaId,
                        programId,
                        setId,
                        userId,
                        sessionUserId,
                        pageNo,
                        pageSize,
                        isExport,
                        searchText);
                }

                if (dt != null && dt.Columns.Count == 1 && dt.Columns.Contains("Message"))
                {
                    dt = GetPivotRowsByQuery(
                        db,
                        fromDate,
                        toDate,
                        divisionalOfficeId,
                        regionalOfficeId,
                        areaOfficeId,
                        divisionId,
                        districtId,
                        thanaId,
                        programId,
                        setId,
                        userId,
                        sessionUserId,
                        pageNo,
                        pageSize,
                        isExport,
                        searchText);
                }

                if (dt != null && userId.HasValue && userId.Value > 0)
                {
                    DataTable? assignedProviders = db.GetDataTableByQuery(@"
                        SELECT DISTINCT
                            PM.ProviderId,
                            PM.ProviderCode,
                            PM.ProviderName
                        FROM dbo.tbl_UserWiseProviderAssignMaster UM WITH (NOLOCK)
                        INNER JOIN dbo.tbl_UserWiseProviderAssignDetails UD WITH (NOLOCK)
                            ON UD.UserWiseProviderAssignMasterId = UM.UserWiseProviderAssignMasterId
                        INNER JOIN dbo.tbl_Provider_Master PM WITH (NOLOCK)
                            ON PM.ProviderId = UD.ProviderId
                        WHERE UM.UserId = @UserId
                          AND (@ProgramId IS NULL OR UD.ProgramId = @ProgramId);",
                        new List<SqlParameter>
                        {
                            new SqlParameter("@UserId", userId.Value),
                            new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                        });

                    FilterByAssignedProviders(dt, assignedProviders);
                }

                db.SqlConnectionClose();

                if (dt == null) return list;
                if (dt.Columns.Count == 1 && dt.Columns.Contains("Message")) return list;

                foreach (DataRow row in dt.Rows)
                {
                    var map = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                    foreach (DataColumn col in dt.Columns)
                    {
                        object? value = row[col];
                        map[col.ColumnName] = value == DBNull.Value ? null : value;
                    }
                    list.Add(map);
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static void FilterByAssignedProviders(DataTable report, DataTable? assignedProviders)
        {
            if (assignedProviders == null || assignedProviders.Rows.Count == 0)
            {
                report.Clear();
                return;
            }

            var providerIds = new HashSet<int>();
            var providerCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var providerNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in assignedProviders.Rows)
            {
                if (row.Table.Columns.Contains("ProviderId") && row["ProviderId"] != DBNull.Value)
                    providerIds.Add(Convert.ToInt32(row["ProviderId"]));
                if (row.Table.Columns.Contains("ProviderCode") && row["ProviderCode"] != DBNull.Value)
                    providerCodes.Add(Convert.ToString(row["ProviderCode"]) ?? string.Empty);
                if (row.Table.Columns.Contains("ProviderName") && row["ProviderName"] != DBNull.Value)
                    providerNames.Add(Convert.ToString(row["ProviderName"]) ?? string.Empty);
            }

            bool hasProviderId = report.Columns.Contains("ProviderId");
            bool hasProviderCode = report.Columns.Contains("ProviderCode");
            bool hasProviderName = report.Columns.Contains("ProviderName");

            if (!hasProviderId && !hasProviderCode && !hasProviderName)
                return;

            foreach (DataRow row in report.Rows.Cast<DataRow>().ToList())
            {
                bool matches =
                    (hasProviderId && row["ProviderId"] != DBNull.Value && providerIds.Contains(Convert.ToInt32(row["ProviderId"]))) ||
                    (hasProviderCode && row["ProviderCode"] != DBNull.Value && providerCodes.Contains(Convert.ToString(row["ProviderCode"]) ?? string.Empty)) ||
                    (hasProviderName && row["ProviderName"] != DBNull.Value && providerNames.Contains(Convert.ToString(row["ProviderName"]) ?? string.Empty));

                if (!matches)
                    report.Rows.Remove(row);
            }
        }

        private static DataTable? GetPivotRowsByQuery(
            DataAccessManager db,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? programId,
            int? setId,
            int? userId,
            int? sessionUserId,
            int pageNo,
            int pageSize,
            bool isExport,
            string? searchText)
        {
            // First fetch the list of programs that have assignments
            var programsDt = db.GetDataTableByQuery(@"
                SELECT DISTINCT P.ProgramId, P.ProgramShortName
                FROM dbo.tbl_PM_Program P WITH (NOLOCK)
                INNER JOIN dbo.tbl_UserWiseProviderAssignDetails UPAD WITH (NOLOCK) ON UPAD.ProgramId = P.ProgramId
                WHERE P.IsActive = 1;
            ", new List<SqlParameter>());

            var progSelectInner = new System.Text.StringBuilder();
            var progJoin = new System.Text.StringBuilder();

            if (programsDt != null)
            {
                foreach (DataRow row in programsDt.Rows)
                {
                    string shortName = Convert.ToString(row["ProgramShortName"]) ?? string.Empty;
                    int id = Convert.ToInt32(row["ProgramId"]);
                    if (string.IsNullOrEmpty(shortName)) continue;

                    progSelectInner.AppendFormat(", UA_{0}.AssignedUserName AS [UserAssigned_{0}], UA_{0}.AssignedUserAreaName AS [AreaOfficeUser_{0}], UA_{0}.AssignedUserRegionalName AS [RegionalOfficeUser_{0}]", shortName);
                    progJoin.AppendFormat(@"
                OUTER APPLY (
                    SELECT TOP 1
                        AssignedUserName = AU.UserName,
                        AssignedUserAreaName = UAO.AreaOfficeName,
                        AssignedUserRegionalName = URO.RegionalOfficeName
                    FROM dbo.tbl_UserWiseProviderAssignDetails UPAD WITH (NOLOCK)
                    INNER JOIN dbo.tbl_UserWiseProviderAssignMaster UPAM WITH (NOLOCK) ON UPAM.UserWiseProviderAssignMasterId = UPAD.UserWiseProviderAssignMasterId
                    INNER JOIN dbo.tbl_Auth_User AU WITH (NOLOCK) ON AU.UserId = UPAM.UserId
                    LEFT JOIN dbo.tbl_Office_Area UAO WITH (NOLOCK) ON UAO.AreaOfficeId = AU.AreaOfficeId
                    LEFT JOIN dbo.tbl_Office_Regional URO WITH (NOLOCK) ON URO.RegionalOfficeId = UAO.RegionalOfficeId
                    WHERE UPAD.ProviderId = PRO.ProviderId AND UPAD.ProgramId = {0}
                ) UA_{1}", id, shortName);
                }
            }

            var query = @"
                DECLARE @IsSuperAdmin BIT = 0;
                DECLARE @AreaOfficeIds NVARCHAR(MAX) = NULL;

                SELECT 
                      @IsSuperAdmin = ISNULL(U.IsSuperAdmin, 0)
                    , @AreaOfficeIds = U.AreaOfficeIds
                FROM dbo.tbl_Auth_User U WITH (NOLOCK)
                WHERE U.UserId = @SessionUserId;

                SELECT
                      S.SubmissionId
                    , SetName = ISNULL(NULLIF(S.SetName, ''), CLS.SetName)
                    , ProgramName = PM.ProgramName
                    , ProviderCode = PRO.ProviderCode
                    , ProviderName = PRO.ProviderName
                    , Outlet = PRO.Outlet
                    , MobileNo = PRO.MobileNo
                    , WardOrMarket = PRO.WardOrMarket
                    , AreaOfficeName = AO.AreaOfficeName
                    , DivisionName = DV.DivisionName
                    , DistrictName = DS.DistrictName
                    , ThanaName = TH.ThanaName
                    , UserName = U.UserName
                    " + progSelectInner.ToString() + @"
                    , QB.QuestionTitle
                    , AnswerText = COALESCE(
                        NULLIF(LTRIM(RTRIM(A.AnswerText)), ''),
                        CASE 
                            WHEN ISJSON(A.OptionTextsJson) = 1 THEN 
                                (SELECT STRING_AGG(OptionText, ', ') FROM OPENJSON(A.OptionTextsJson) WITH (OptionText NVARCHAR(MAX) '$.OptionText'))
                            ELSE NULL 
                        END,
                        A.SelectedOptionIdsJson
                    )
                    , SortOrder = ISNULL(SQ.SortOrder, 999999)
                    , SubmittedAt = ISNULL(S.SubmittedAt, S.CreatedAt)
                FROM dbo.tbl_CheckList_Submission S WITH (NOLOCK)
                INNER JOIN dbo.tbl_CheckList_Answer A WITH (NOLOCK)
                    ON A.SubmissionId = S.SubmissionId
                LEFT JOIN dbo.tbl_CheckList_QuestionBank QB WITH (NOLOCK)
                    ON QB.QuestionId = A.QuestionId
                LEFT JOIN dbo.tbl_CheckList_SetQuestion SQ WITH (NOLOCK)
                    ON SQ.SetQuestionId = A.SetQuestionId
                LEFT JOIN dbo.tbl_CheckList_Set CLS WITH (NOLOCK)
                    ON CLS.SetId = S.SetId
                LEFT JOIN dbo.tbl_PM_Program PM WITH (NOLOCK)
                    ON PM.ProgramId = S.ProgramId
                LEFT JOIN dbo.tbl_Provider_Master PRO WITH (NOLOCK)
                    ON PRO.ProviderId = S.ProviderId
                LEFT JOIN dbo.tbl_Geo_Thana TH WITH (NOLOCK)
                    ON TH.ThanaId = PRO.ThanaId
                LEFT JOIN dbo.tbl_Geo_District DS WITH (NOLOCK)
                    ON DS.DistrictId = TH.DistrictId
                LEFT JOIN dbo.tbl_Geo_Division DV WITH (NOLOCK)
                    ON DV.DivisionId = DS.DivisionId
                LEFT JOIN dbo.tbl_Auth_User U WITH (NOLOCK)
                    ON U.UserId = S.UserId
                LEFT JOIN dbo.tbl_AreaOfficeWiseDistrictThanaDetail AOWDT WITH (NOLOCK)
                    ON AOWDT.ThanaId = PRO.ThanaId
                LEFT JOIN dbo.tbl_AreaOfficeWiseDistrictThanaMaster AOWMT WITH (NOLOCK)
                    ON AOWMT.AreaOfficeWiseDistrictThanaMasterId = AOWDT.AreaOfficeWiseDistrictThanaMasterId
                LEFT JOIN dbo.tbl_Office_Area AO WITH (NOLOCK)
                    ON AO.AreaOfficeId = AOWMT.AreaOfficeId
                LEFT JOIN dbo.tbl_Office_Regional RO WITH (NOLOCK)
                    ON RO.RegionalOfficeId = AO.RegionalOfficeId
                LEFT JOIN dbo.tbl_Office_Divisional DI WITH (NOLOCK)
                    ON DI.DivisionalOfficeId = RO.DivisionalOfficeId
                " + progJoin.ToString() + @"
                WHERE PRO.IsActive = 1
                  AND ISNULL(S.IsDraft, 0) = 0
                  AND (@FromDate IS NULL OR ISNULL(S.SubmittedAt, S.CreatedAt) >= @FromDate)
                  AND (@ToDate IS NULL OR ISNULL(S.SubmittedAt, S.CreatedAt) < DATEADD(DAY, 1, @ToDate))
                  AND (@ProgramId IS NULL OR S.ProgramId = @ProgramId)
                  AND (@SetId IS NULL OR S.SetId = @SetId)
                  AND (@UserId IS NULL OR S.UserId = @UserId)
                  AND (@AreaOfficeId IS NULL OR AO.AreaOfficeId = @AreaOfficeId)
                  AND (@RegionalOfficeId IS NULL OR RO.RegionalOfficeId = @RegionalOfficeId)
                  AND (@DivisionalOfficeId IS NULL OR DI.DivisionalOfficeId = @DivisionalOfficeId)
                  AND (@ThanaId IS NULL OR PRO.ThanaId = @ThanaId)
                  AND (@DistrictId IS NULL OR DS.DistrictId = @DistrictId)
                  AND (@DivisionId IS NULL OR DV.DivisionId = @DivisionId)
                  AND (@SearchText IS NULL 
                       OR PRO.ProviderName LIKE '%' + @SearchText + '%' 
                       OR PRO.ProviderCode LIKE '%' + @SearchText + '%' 
                       OR PRO.MobileNo LIKE '%' + @SearchText + '%' 
                       OR PRO.Outlet LIKE '%' + @SearchText + '%' 
                       OR PRO.WardOrMarket LIKE '%' + @SearchText + '%' 
                       OR U.UserName LIKE '%' + @SearchText + '%'
                       OR CLS.SetName LIKE '%' + @SearchText + '%')
                  AND
                  (
                        @SessionUserId IS NULL
                        OR @IsSuperAdmin = 1
                        OR (
                            EXISTS
                            (
                                SELECT 1
                                FROM dbo.tbl_User_ProgrameDetail PD WITH (NOLOCK)
                                WHERE PD.ProgramId = S.ProgramId
                                  AND PD.UserId = @SessionUserId
                                  AND ISNULL(PD.IsActive, 1) = 1
                            )
                            AND (
                                @AreaOfficeIds IS NULL
                                OR LTRIM(RTRIM(@AreaOfficeIds)) = ''
                                OR AO.AreaOfficeId IN (
                                    SELECT TRY_CONVERT(INT, LTRIM(RTRIM(value)))
                                    FROM STRING_SPLIT(@AreaOfficeIds, ',')
                                    WHERE TRY_CONVERT(INT, LTRIM(RTRIM(value))) IS NOT NULL
                                )
                            )
                        )
                  )
                ORDER BY
                      ISNULL(S.SubmittedAt, S.CreatedAt) DESC
                    , S.SubmissionId DESC
                    , ISNULL(SQ.SortOrder, 999999)
                    , QB.QuestionTitle;";

            var source = db.GetDataTableByQuery(query,
                new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@SetId", (object?)setId ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@SessionUserId", (object?)sessionUserId ?? DBNull.Value),
                    new SqlParameter("@SearchText", (object?)searchText ?? DBNull.Value)
                });

            var dt = PivotAnswerRows(source);
            if (dt != null)
            {
                int totalCount = dt.Rows.Count;
                foreach (DataRow row in dt.Rows)
                {
                    row["TotalCount"] = totalCount;
                }

                if (!isExport)
                {
                    int offset = (pageNo - 1) * pageSize;
                    var pagedDt = dt.Clone();
                    var pageRows = dt.AsEnumerable().Skip(offset).Take(pageSize);
                    foreach (var r in pageRows)
                    {
                        pagedDt.ImportRow(r);
                    }
                    dt = pagedDt;
                }
            }

            return dt;
        }

        private static DataTable? PivotAnswerRows(DataTable? source)
        {
            if (source == null) return null;

            var table = new DataTable();
            table.Columns.Add("SubmissionId", typeof(int));
            table.Columns.Add("SetName", typeof(string));
            table.Columns.Add("SubmittedAt", typeof(string));
            table.Columns.Add("ProgramName", typeof(string));
            table.Columns.Add("ProviderCode", typeof(string));
            table.Columns.Add("ProviderName", typeof(string));
            table.Columns.Add("Outlet", typeof(string));
            table.Columns.Add("MobileNo", typeof(string));
            table.Columns.Add("WardOrMarket", typeof(string));
            table.Columns.Add("AreaOfficeName", typeof(string));
            table.Columns.Add("DivisionName", typeof(string));
            table.Columns.Add("DistrictName", typeof(string));
            table.Columns.Add("ThanaName", typeof(string));
            table.Columns.Add("UserName", typeof(string));
            table.Columns.Add("TotalCount", typeof(int));

            // Pre-add all dynamic assignment columns from source table to target table
            foreach (DataColumn col in source.Columns)
            {
                string colName = col.ColumnName;
                if (colName == "SubmissionId" || colName == "SetName" || colName == "SubmittedAt" ||
                    colName == "ProgramName" || colName == "ProviderCode" || colName == "ProviderName" ||
                    colName == "Outlet" || colName == "MobileNo" || colName == "WardOrMarket" || colName == "AreaOfficeName" ||
                    colName == "DivisionName" || colName == "DistrictName" || colName == "ThanaName" ||
                    colName == "UserName" || colName == "TotalCount" || colName == "QuestionTitle" ||
                    colName == "AnswerText" || colName == "SortOrder")
                {
                    continue;
                }

                if (!table.Columns.Contains(colName))
                {
                    table.Columns.Add(colName, col.DataType);
                }
            }

            var rows = new Dictionary<int, DataRow>();

            foreach (DataRow sourceRow in source.Rows)
            {
                if (sourceRow["SubmissionId"] == DBNull.Value)
                    continue;

                int submissionId = Convert.ToInt32(sourceRow["SubmissionId"]);
                if (!rows.TryGetValue(submissionId, out DataRow? targetRow))
                {
                    targetRow = table.NewRow();
                    targetRow["SubmissionId"] = submissionId;
                    targetRow["SetName"] = ToSafeString(sourceRow, "SetName");
                    targetRow["ProgramName"] = ToSafeString(sourceRow, "ProgramName");
                    targetRow["ProviderCode"] = ToSafeString(sourceRow, "ProviderCode");
                    targetRow["ProviderName"] = ToSafeString(sourceRow, "ProviderName");
                    targetRow["Outlet"] = ToSafeString(sourceRow, "Outlet");
                    targetRow["MobileNo"] = ToSafeString(sourceRow, "MobileNo");
                    targetRow["WardOrMarket"] = ToSafeString(sourceRow, "WardOrMarket");
                    targetRow["AreaOfficeName"] = ToSafeString(sourceRow, "AreaOfficeName");
                    targetRow["DivisionName"] = ToSafeString(sourceRow, "DivisionName");
                    targetRow["DistrictName"] = ToSafeString(sourceRow, "DistrictName");
                    targetRow["ThanaName"] = ToSafeString(sourceRow, "ThanaName");
                    targetRow["UserName"] = ToSafeString(sourceRow, "UserName");
                    targetRow["TotalCount"] = sourceRow.Table.Columns.Contains("TotalCount") && sourceRow["TotalCount"] != DBNull.Value ? Convert.ToInt32(sourceRow["TotalCount"]) : 0;

                    // Copy the values for all the pre-added dynamic columns
                    foreach (DataColumn col in source.Columns)
                    {
                        string colName = col.ColumnName;
                        if (table.Columns.Contains(colName) &&
                            colName != "SubmissionId" && colName != "SetName" && colName != "SubmittedAt" &&
                            colName != "ProgramName" && colName != "ProviderCode" && colName != "ProviderName" &&
                            colName != "Outlet" && colName != "MobileNo" && colName != "WardOrMarket" && colName != "AreaOfficeName" &&
                            colName != "DivisionName" && colName != "DistrictName" && colName != "ThanaName" &&
                            colName != "UserName" && colName != "TotalCount")
                        {
                            targetRow[colName] = sourceRow[colName];
                        }
                    }

                    if (sourceRow.Table.Columns.Contains("SubmittedAt") && sourceRow["SubmittedAt"] != DBNull.Value)
                    {
                        var dtVal = Convert.ToDateTime(sourceRow["SubmittedAt"]);
                        targetRow["SubmittedAt"] = dtVal.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        targetRow["SubmittedAt"] = string.Empty;
                    }

                    table.Rows.Add(targetRow);
                    rows.Add(submissionId, targetRow);
                }

                string questionTitle = ToSafeString(sourceRow, "QuestionTitle");
                if (string.IsNullOrWhiteSpace(questionTitle))
                    continue;

                string columnName = questionTitle.Trim();
                if (!table.Columns.Contains(columnName))
                    table.Columns.Add(columnName, typeof(string));

                targetRow[columnName] = ToSafeString(sourceRow, "AnswerText");
            }

            return table;
        }

        private static string ToSafeString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return string.Empty;

            return Convert.ToString(row[columnName]) ?? string.Empty;
        }
    }
}
