using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ChecklistResponse;

namespace EPROGRAM.DAL.Repositories.ChecklistResponse
{
    public class POWiseVisitSummaryRepository
    {
        public List<POWiseVisitSummaryPopupDao> GetProviderPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            var list = new List<POWiseVisitSummaryPopupDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                int? programId = ResolveProgramId(db, programShortName);
                int? userId = ResolveUserId(db, poCode);
                if (!programId.HasValue || !userId.HasValue)
                {
                    db.SqlConnectionClose();
                    return list;
                }
                var param = BuildFilterParameters(
                    fromDate,
                    toDate,
                    programId.Value,
                    userId.Value,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);
                DataTable? dt = db.GetDataTable("sp_Provider_POWiseVisitSummaryReport_GetList", param);
                db.SqlConnectionClose();
                if (dt == null) return list;
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new POWiseVisitSummaryPopupDao
                    {
                        SubmissionId = 0,
                        ProviderId = row.Table.Columns.Contains("ProviderId") ? (row.Field<int?>("ProviderId") ?? 0) : 0,
                        ProgramId = row.Table.Columns.Contains("ProgramId") ? (row.Field<int?>("ProgramId") ?? 0) : 0,
                        ProgramShortName = row.Table.Columns.Contains("ProgramName") ? (row.Field<string>("ProgramName") ?? string.Empty) : string.Empty,
                        ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (row.Field<string>("ProviderCode") ?? string.Empty) : string.Empty,
                        ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? string.Empty) : string.Empty,
                        PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? string.Empty) : string.Empty,
                        MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? string.Empty) : string.Empty,
                        Division = row.Table.Columns.Contains("DivisionName") ? (row.Field<string>("DivisionName") ?? string.Empty) : string.Empty,
                        District = row.Table.Columns.Contains("DistrictName") ? (row.Field<string>("DistrictName") ?? string.Empty) : string.Empty,
                        Upazila = row.Table.Columns.Contains("ThanaName") ? (row.Field<string>("ThanaName") ?? string.Empty) : string.Empty,
                        UnionName = row.Table.Columns.Contains("UnionName") ? (row.Field<string>("UnionName") ?? string.Empty) : string.Empty,
                        DivisionId = row.Table.Columns.Contains("DivisionId") ? row.Field<int?>("DivisionId") : null,
                        DistrictId = row.Table.Columns.Contains("DistrictId") ? row.Field<int?>("DistrictId") : null,
                        ThanaId = row.Table.Columns.Contains("ThanaId") ? row.Field<int?>("ThanaId") : null,
                        WardOrMarket = row.Table.Columns.Contains("WardOrMarket") ? (row.Field<string>("WardOrMarket") ?? string.Empty) : string.Empty,
                        Remarks = row.Table.Columns.Contains("Remarks") ? (row.Field<string>("Remarks") ?? string.Empty) : string.Empty,
                        SubmittedAt = null,
                        Address = string.Empty,
                        UserId = row.Table.Columns.Contains("AssignedUserId") ? row.Field<int?>("AssignedUserId") : null,
                        UserName = row.Table.Columns.Contains("UserName") ? (row.Field<string>("UserName") ?? string.Empty) : string.Empty,
                        SetName = string.Empty,
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") ? row.Field<int?>("AreaOfficeId") : null,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") ? (row.Field<string>("AreaOfficeName") ?? string.Empty) : string.Empty,
                        RegionalOfficeId = row.Table.Columns.Contains("RegionalOfficeId") ? row.Field<int?>("RegionalOfficeId") : null,
                        RegionalOfficeName = row.Table.Columns.Contains("RegionalOfficeName") ? (row.Field<string>("RegionalOfficeName") ?? string.Empty) : string.Empty,
                        DivisionalOfficeId = row.Table.Columns.Contains("DivisionalOfficeId") ? row.Field<int?>("DivisionalOfficeId") : null,
                        DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName") ? (row.Field<string>("DivisionalOfficeName") ?? string.Empty) : string.Empty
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
        public List<POWiseVisitSummaryPopupDao> GetVisitPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            var list = new List<POWiseVisitSummaryPopupDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int? programId = ResolveProgramId(db, programShortName);
                int? userId = ResolveUserId(db, poCode);
                if (!programId.HasValue || !userId.HasValue)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var param = BuildFilterParameters(
                    fromDate,
                    toDate,
                    programId.Value,
                    userId.Value,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);

                DataTable? dt = db.GetDataTable("sp_GET_Provider_POWiseVisitSummaryReport_CheckList_Submission", param);
                db.SqlConnectionClose();
                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new POWiseVisitSummaryPopupDao
                    {
                        SubmissionId = row.Table.Columns.Contains("SubmissionId") ? (row.Field<int?>("SubmissionId") ?? 0) : 0,
                        ProviderId = row.Table.Columns.Contains("ProviderId") ? (row.Field<int?>("ProviderId") ?? 0) : 0,
                        ProgramId = row.Table.Columns.Contains("ProgramId") ? (row.Field<int?>("ProgramId") ?? 0) : 0,
                        ProgramShortName = row.Table.Columns.Contains("ProgramShortName") ? (row.Field<string>("ProgramShortName") ?? string.Empty) : string.Empty,
                        ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (row.Field<string>("ProviderCode") ?? string.Empty) : string.Empty,
                        ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? string.Empty) : string.Empty,
                        PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? string.Empty) : string.Empty,
                        MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? string.Empty) : string.Empty,
                        Division = row.Table.Columns.Contains("Division") ? (row.Field<string>("Division") ?? string.Empty) : string.Empty,
                        District = row.Table.Columns.Contains("District") ? (row.Field<string>("District") ?? string.Empty) : string.Empty,
                        Upazila = row.Table.Columns.Contains("Upazila") ? (row.Field<string>("Upazila") ?? string.Empty) : string.Empty,
                        UnionName = row.Table.Columns.Contains("UnionName") ? (row.Field<string>("UnionName") ?? string.Empty) : string.Empty,
                        DivisionId = row.Table.Columns.Contains("DivisionId") ? row.Field<int?>("DivisionId") : null,
                        DistrictId = row.Table.Columns.Contains("DistrictId") ? row.Field<int?>("DistrictId") : null,
                        ThanaId = row.Table.Columns.Contains("ThanaId") ? row.Field<int?>("ThanaId") : null,
                        WardOrMarket = row.Table.Columns.Contains("WardOrMarket") ? (row.Field<string>("WardOrMarket") ?? string.Empty) : string.Empty,
                        Remarks = row.Table.Columns.Contains("Remarks") ? (row.Field<string>("Remarks") ?? string.Empty) : string.Empty,
                        SubmittedAt = row.Table.Columns.Contains("SubmittedAt") ? row.Field<DateTime?>("SubmittedAt") : null,
                        Address = row.Table.Columns.Contains("Address") ? (row.Field<string>("Address") ?? string.Empty) : string.Empty,
                        UserId = row.Table.Columns.Contains("UserId") ? row.Field<int?>("UserId") : null,
                        UserName = row.Table.Columns.Contains("UserName") ? (row.Field<string>("UserName") ?? string.Empty) : string.Empty,
                        SetName = row.Table.Columns.Contains("SetName") ? (row.Field<string>("SetName") ?? string.Empty) : string.Empty,
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") ? row.Field<int?>("AreaOfficeId") : null,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") ? (row.Field<string>("AreaOfficeName") ?? string.Empty) : string.Empty,
                        RegionalOfficeId = row.Table.Columns.Contains("RegionalOfficeId") ? row.Field<int?>("RegionalOfficeId") : null,
                        RegionalOfficeName = row.Table.Columns.Contains("RegionalOfficeName") ? (row.Field<string>("RegionalOfficeName") ?? string.Empty) : string.Empty,
                        DivisionalOfficeId = row.Table.Columns.Contains("DivisionalOfficeId") ? row.Field<int?>("DivisionalOfficeId") : null,
                        DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName") ? (row.Field<string>("DivisionalOfficeName") ?? string.Empty) : string.Empty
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

        public List<POWiseVisitSummaryPopupDao> GetProviderVisitedPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            var list = new List<POWiseVisitSummaryPopupDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int? programId = ResolveProgramId(db, programShortName);
                int? userId = ResolveUserId(db, poCode);
                if (!programId.HasValue || !userId.HasValue)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var param = BuildFilterParameters(
                    fromDate,
                    toDate,
                    programId.Value,
                    userId.Value,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);

                DataTable? dt = db.GetDataTable("sp_GET_Provider_POWiseVisitSummaryReport_For_ProviderVisited", param);
                db.SqlConnectionClose();
                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new POWiseVisitSummaryPopupDao
                    {
                        SubmissionId = row.Table.Columns.Contains("SubmissionId") ? (row.Field<int?>("SubmissionId") ?? 0) : 0,
                        ProviderId = row.Table.Columns.Contains("ProviderId") ? (row.Field<int?>("ProviderId") ?? 0) : 0,
                        ProgramId = row.Table.Columns.Contains("ProgramId") ? (row.Field<int?>("ProgramId") ?? 0) : 0,
                        ProgramShortName = row.Table.Columns.Contains("ProgramShortName") ? (row.Field<string>("ProgramShortName") ?? string.Empty) : string.Empty,
                        ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (row.Field<string>("ProviderCode") ?? string.Empty) : string.Empty,
                        ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? string.Empty) : string.Empty,
                        PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? string.Empty) : string.Empty,
                        MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? string.Empty) : string.Empty,
                        Division = row.Table.Columns.Contains("Division") ? (row.Field<string>("Division") ?? string.Empty) : string.Empty,
                        District = row.Table.Columns.Contains("District") ? (row.Field<string>("District") ?? string.Empty) : string.Empty,
                        Upazila = row.Table.Columns.Contains("Upazila") ? (row.Field<string>("Upazila") ?? string.Empty) : string.Empty,
                        UnionName = row.Table.Columns.Contains("UnionName") ? (row.Field<string>("UnionName") ?? string.Empty) : string.Empty,
                        DivisionId = row.Table.Columns.Contains("DivisionId") ? row.Field<int?>("DivisionId") : null,
                        DistrictId = row.Table.Columns.Contains("DistrictId") ? row.Field<int?>("DistrictId") : null,
                        ThanaId = row.Table.Columns.Contains("ThanaId") ? row.Field<int?>("ThanaId") : null,
                        WardOrMarket = row.Table.Columns.Contains("WardOrMarket") ? (row.Field<string>("WardOrMarket") ?? string.Empty) : string.Empty,
                        Remarks = row.Table.Columns.Contains("Remarks") ? (row.Field<string>("Remarks") ?? string.Empty) : string.Empty,
                        SubmittedAt = row.Table.Columns.Contains("SubmittedAt") ? row.Field<DateTime?>("SubmittedAt") : null,
                        Address = row.Table.Columns.Contains("Address") ? (row.Field<string>("Address") ?? string.Empty) : string.Empty,
                        UserId = row.Table.Columns.Contains("UserId") ? row.Field<int?>("UserId") : null,
                        UserName = row.Table.Columns.Contains("UserName") ? (row.Field<string>("UserName") ?? string.Empty) : string.Empty,
                        SetName = row.Table.Columns.Contains("SetName") ? (row.Field<string>("SetName") ?? string.Empty) : string.Empty,
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") ? row.Field<int?>("AreaOfficeId") : null,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") ? (row.Field<string>("AreaOfficeName") ?? string.Empty) : string.Empty,
                        RegionalOfficeId = row.Table.Columns.Contains("RegionalOfficeId") ? row.Field<int?>("RegionalOfficeId") : null,
                        RegionalOfficeName = row.Table.Columns.Contains("RegionalOfficeName") ? (row.Field<string>("RegionalOfficeName") ?? string.Empty) : string.Empty,
                        DivisionalOfficeId = row.Table.Columns.Contains("DivisionalOfficeId") ? row.Field<int?>("DivisionalOfficeId") : null,
                        DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName") ? (row.Field<string>("DivisionalOfficeName") ?? string.Empty) : string.Empty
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

        public List<POWiseVisitSummaryPopupDao> GetRepeatedVisitPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            var list = new List<POWiseVisitSummaryPopupDao>();
            DataAccessManager db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int? programId = ResolveProgramId(db, programShortName);
                int? userId = ResolveUserId(db, poCode);
                if (!programId.HasValue || !userId.HasValue)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var param = BuildFilterParameters(
                    fromDate,
                    toDate,
                    programId.Value,
                    userId.Value,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);

                try
                {
                    DataTable? dt = db.GetDataTable("sp_GET_Provider_POWiseVisitSummaryReport_For_RepeatedVisit", param);
                    db.SqlConnectionClose();
                    return MapPopupTable(dt);
                }
                catch (SqlException)
                {
                    db.SqlConnectionClose(true);
                    db = new DataAccessManager();
                    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                    DataTable? dt = db.GetDataTable("sp_GET_Provider_POWiseVisitSummaryReport_CheckList_Submission", param);
                    db.SqlConnectionClose();
                    return GetRepeatedRows(MapPopupTable(dt));
                }
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<POWiseVisitSummaryPopupDao> GetNonVisitedPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            var list = new List<POWiseVisitSummaryPopupDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int? programId = ResolveProgramId(db, programShortName);
                int? userId = ResolveUserId(db, poCode);
                if (!programId.HasValue || !userId.HasValue)
                {
                    db.SqlConnectionClose();
                    return list;
                }

                var param = BuildFilterParameters(
                    fromDate,
                    toDate,
                    programId.Value,
                    userId.Value,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);

                DataTable? dt = db.GetDataTable("sp_GET_Provider_POWiseVisitSummaryReport_For_NonVisited", param);
                db.SqlConnectionClose();
                return MapPopupTable(dt);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<POWiseVisitSummaryDao> GetVisitSummary(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            var list = new List<POWiseVisitSummaryDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = BuildFilterParameters(
                    fromDate,
                    toDate,
                    programId,
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);

                DataTable? dt = db.GetDataTable("usp_PO_Visit_Summary_ImageFormat", param);

                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new POWiseVisitSummaryDao
                    {
                        POCode = row.Table.Columns.Contains("POCode") ? (row.Field<string>("POCode") ?? string.Empty) : string.Empty,
                        POName = row.Table.Columns.Contains("POName") ? (row.Field<string>("POName") ?? string.Empty) : string.Empty,

                        BSP_TotalProvider = ReadInt(row, "BSP_TotalProvider") ?? 0,
                        BSP_ProviderVisited = ReadInt(row, "BSP_ProviderVisited") ?? 0,
                        BSP_TotalVisit = ReadInt(row, "BSP_TotalVisit") ?? 0,
                        BSP_RepeatedVisit = ReadInt(row, "BSP_RepeatedVisit") ?? 0,
                        BSP_NonVisited = ReadInt(row, "BSP_NonVisited") ?? 0,

                        GSP_TotalProvider = ReadInt(row, "GSP_TotalProvider") ?? 0,
                        GSP_ProviderVisited = ReadInt(row, "GSP_ProviderVisited") ?? 0,
                        GSP_TotalVisit = ReadInt(row, "GSP_TotalVisit") ?? 0,
                        GSP_RepeatedVisit = ReadInt(row, "GSP_RepeatedVisit") ?? 0,
                        GSP_NonVisited = ReadInt(row, "GSP_NonVisited") ?? 0,

                        PSP_TotalProvider = ReadInt(row, "PSP_TotalProvider") ?? 0,
                        PSP_ProviderVisited = ReadInt(row, "PSP_ProviderVisited") ?? 0,
                        PSP_TotalVisit = ReadInt(row, "PSP_TotalVisit") ?? 0,
                        PSP_RepeatedVisit = ReadInt(row, "PSP_RepeatedVisit") ?? 0,
                        PSP_NonVisited = ReadInt(row, "PSP_NonVisited") ?? 0,

                        RSP_TotalProvider = ReadInt(row, "RSP_TotalProvider") ?? 0,
                        RSP_ProviderVisited = ReadInt(row, "RSP_ProviderVisited") ?? 0,
                        RSP_TotalVisit = ReadInt(row, "RSP_TotalVisit") ?? 0,
                        RSP_RepeatedVisit = ReadInt(row, "RSP_RepeatedVisit") ?? 0,
                        RSP_NonVisited = ReadInt(row, "RSP_NonVisited") ?? 0,

                        MMS_TotalProvider = ReadInt(row, "MMS_TotalProvider") ?? 0,
                        MMS_ProviderVisited = ReadInt(row, "MMS_ProviderVisited") ?? 0,
                        MMS_TotalVisit = ReadInt(row, "MMS_TotalVisit") ?? 0,
                        MMS_RepeatedVisit = ReadInt(row, "MMS_RepeatedVisit") ?? 0,
                        MMS_NonVisited = ReadInt(row, "MMS_NonVisited") ?? 0,

                        VSP_TotalProvider = ReadInt(row, "VSP_TotalProvider") ?? 0,
                        VSP_ProviderVisited = ReadInt(row, "VSP_ProviderVisited") ?? 0,
                        VSP_TotalVisit = ReadInt(row, "VSP_TotalVisit") ?? 0,
                        VSP_RepeatedVisit = ReadInt(row, "VSP_RepeatedVisit") ?? 0,
                        VSP_NonVisited = ReadInt(row, "VSP_NonVisited") ?? 0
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

        private int? ResolveProgramId(DataAccessManager db, string programShortName)
        {
            if (string.IsNullOrWhiteSpace(programShortName)) return null;

            const string sql = @"
SELECT TOP 1 ProgramId
FROM dbo.tbl_PM_Program WITH (NOLOCK)
WHERE UPPER(LTRIM(RTRIM(ProgramShortName))) = @ProgramShortName
ORDER BY ProgramId;";

            var dt = db.GetDataTableByQuery(sql, new List<SqlParameter>
            {
                new SqlParameter("@ProgramShortName", programShortName.Trim().ToUpperInvariant())
            });

            if (dt == null || dt.Rows.Count == 0) return null;
            return dt.Rows[0].Field<int?>("ProgramId");
        }

        private int? ResolveUserId(DataAccessManager db, string poCode)
        {
            if (string.IsNullOrWhiteSpace(poCode)) return null;

            const string sql = @"
SELECT TOP 1 UserId
FROM dbo.tbl_Auth_User WITH (NOLOCK)
WHERE LoginName = @POCode
   OR TRY_CONVERT(NVARCHAR(100), UserId) = @POCode
ORDER BY UserId;";

            var dt = db.GetDataTableByQuery(sql, new List<SqlParameter>
            {
                new SqlParameter("@POCode", poCode.Trim())
            });

            if (dt == null || dt.Rows.Count == 0) return null;
            return dt.Rows[0].Field<int?>("UserId");
        }

        private static List<POWiseVisitSummaryPopupDao> MapPopupTable(DataTable? dt)
        {
            var list = new List<POWiseVisitSummaryPopupDao>();
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new POWiseVisitSummaryPopupDao
                {
                    SubmissionId = ReadInt(row, "SubmissionId") ?? 0,
                    ProviderId = ReadInt(row, "ProviderId") ?? 0,
                    ProgramId = ReadInt(row, "ProgramId") ?? 0,
                    ProgramShortName = ReadString(row, "ProgramShortName", "ProgramName"),
                    ProviderCode = ReadString(row, "ProviderCode"),
                    ProviderName = ReadString(row, "ProviderName"),
                    PresentAddress = ReadString(row, "PresentAddress"),
                    MobileNo = ReadString(row, "MobileNo"),
                    Division = ReadString(row, "Division", "DivisionName"),
                    District = ReadString(row, "District", "DistrictName"),
                    Upazila = ReadString(row, "Upazila", "ThanaName"),
                    UnionName = ReadString(row, "UnionName"),
                    DivisionId = ReadInt(row, "DivisionId"),
                    DistrictId = ReadInt(row, "DistrictId"),
                    ThanaId = ReadInt(row, "ThanaId"),
                    WardOrMarket = ReadString(row, "WardOrMarket"),
                    Remarks = ReadString(row, "Remarks"),
                    SubmittedAt = ReadDateTime(row, "SubmittedAt"),
                    Address = ReadString(row, "Address", "PresentAddress"),
                    UserId = ReadInt(row, "UserId", "AssignedUserId"),
                    UserName = ReadString(row, "UserName"),
                    SetName = ReadString(row, "SetName"),
                    AreaOfficeId = ReadInt(row, "AreaOfficeId"),
                    AreaOfficeName = ReadString(row, "AreaOfficeName"),
                    RegionalOfficeId = ReadInt(row, "RegionalOfficeId"),
                    RegionalOfficeName = ReadString(row, "RegionalOfficeName"),
                    DivisionalOfficeId = ReadInt(row, "DivisionalOfficeId"),
                    DivisionalOfficeName = ReadString(row, "DivisionalOfficeName")
                });
            }

            return list;
        }

        private static string ReadString(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (!row.Table.Columns.Contains(columnName)) continue;
                object value = row[columnName];
                if (value == DBNull.Value || value == null) continue;
                return Convert.ToString(value) ?? string.Empty;
            }

            return string.Empty;
        }

        private static int? ReadInt(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (!row.Table.Columns.Contains(columnName)) continue;
                object value = row[columnName];
                if (value == DBNull.Value || value == null) continue;
                return Convert.ToInt32(value);
            }

            return null;
        }

        private static DateTime? ReadDateTime(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (!row.Table.Columns.Contains(columnName)) continue;
                object value = row[columnName];
                if (value == DBNull.Value || value == null) continue;
                return Convert.ToDateTime(value);
            }

            return null;
        }

        private static List<POWiseVisitSummaryPopupDao> GetRepeatedRows(List<POWiseVisitSummaryPopupDao> rows)
        {
            rows.Sort((a, b) =>
            {
                int compare = Nullable.Compare(a.UserId, b.UserId);
                if (compare != 0) return compare;

                compare = a.ProgramId.CompareTo(b.ProgramId);
                if (compare != 0) return compare;

                compare = a.ProviderId.CompareTo(b.ProviderId);
                if (compare != 0) return compare;

                compare = Nullable.Compare(a.SubmittedAt, b.SubmittedAt);
                if (compare != 0) return compare;

                return a.SubmissionId.CompareTo(b.SubmissionId);
            });

            var firstVisitKeys = new HashSet<string>();
            var repeatedRows = new List<POWiseVisitSummaryPopupDao>();

            foreach (var row in rows)
            {
                string key = $"{row.UserId ?? 0}|{row.ProgramId}|{row.ProviderId}";
                if (firstVisitKeys.Add(key)) continue;
                repeatedRows.Add(row);
            }

            repeatedRows.Sort((a, b) => Nullable.Compare(b.SubmittedAt, a.SubmittedAt));
            return repeatedRows;
        }

        private static List<SqlParameter> BuildFilterParameters(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            return new List<SqlParameter>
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
        }
    }
}

