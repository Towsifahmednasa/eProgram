using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProviderEnrollmentRepository
    {
        public List<ProviderEnrollmentListDao> GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId)
        {
            var list = new List<ProviderEnrollmentListDao>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_Enrollment_GetList", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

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

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = row.Table.Columns.Contains("UserId") && row["UserId"] != DBNull.Value
                            ? Convert.ToInt32(row["UserId"])
                            : 0,
                        UserName = row.Table.Columns.Contains("UserName") && row["UserName"] != DBNull.Value
                            ? Convert.ToString(row["UserName"]) ?? string.Empty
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

        public ProviderEnrollmentDropdownDao GetPermittedDropdowns(int? loginUserId)
        {
            var model = new ProviderEnrollmentDropdownDao();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            const string query = @"
DECLARE @IsFullAccess BIT = 0;
DECLARE @HasProgramFullAccess BIT = 0;
DECLARE @LoginArea TABLE (AreaOfficeId INT PRIMARY KEY);
DECLARE @PermittedArea TABLE
(
    AreaOfficeId INT PRIMARY KEY,
    AreaOfficeName NVARCHAR(250),
    RegionalOfficeId INT,
    RegionalOfficeName NVARCHAR(250),
    DivisionalOfficeId INT,
    DivisionalOfficeName NVARCHAR(250)
);
DECLARE @PermittedGeo TABLE
(
    AreaOfficeId INT,
    DivisionId INT,
    DivisionName NVARCHAR(250),
    DistrictId INT,
    DistrictName NVARCHAR(250),
    ThanaId INT,
    ThanaName NVARCHAR(250)
);

SELECT @IsFullAccess =
    CASE
        WHEN ISNULL(U.IsSuperAdmin, 0) = 1 OR ISNULL(U.IsGlobalAccess, 0) = 1 THEN 1
        WHEN NOT EXISTS
        (
            SELECT 1
            FROM STRING_SPLIT(ISNULL(U.AreaOfficeIds, ''), ',')
            WHERE TRY_CONVERT(INT, LTRIM(RTRIM(value))) > 0
        ) THEN 1
        ELSE 0
    END
FROM dbo.tbl_Auth_User U WITH (NOLOCK)
WHERE U.UserId = @LoginUserId;

SELECT @HasProgramFullAccess =
    CASE
        WHEN ISNULL(U.IsSuperAdmin, 0) = 1 OR ISNULL(U.IsGlobalAccess, 0) = 1 THEN 1
        ELSE 0
    END
FROM dbo.tbl_Auth_User U WITH (NOLOCK)
WHERE U.UserId = @LoginUserId;

INSERT INTO @LoginArea (AreaOfficeId)
SELECT DISTINCT TRY_CONVERT(INT, LTRIM(RTRIM(value))) AS AreaOfficeId
FROM dbo.tbl_Auth_User U WITH (NOLOCK)
CROSS APPLY STRING_SPLIT(ISNULL(U.AreaOfficeIds, ''), ',')
WHERE U.UserId = @LoginUserId
  AND TRY_CONVERT(INT, LTRIM(RTRIM(value))) > 0;

INSERT INTO @PermittedArea
(
    AreaOfficeId,
    AreaOfficeName,
    RegionalOfficeId,
    RegionalOfficeName,
    DivisionalOfficeId,
    DivisionalOfficeName
)
    SELECT
        OA.AreaOfficeId,
        OA.AreaOfficeName,
        OA.RegionalOfficeId,
        ORG.RegionalOfficeName,
        ORG.DivisionalOfficeId,
        OD.DivisionalOfficeName
    FROM dbo.tbl_Office_Area OA WITH (NOLOCK)
    INNER JOIN dbo.tbl_Office_Regional ORG WITH (NOLOCK)
        ON OA.RegionalOfficeId = ORG.RegionalOfficeId
    INNER JOIN dbo.tbl_Office_Divisional OD WITH (NOLOCK)
        ON ORG.DivisionalOfficeId = OD.DivisionalOfficeId
    WHERE ISNULL(OA.IsActive, 0) = 1
      AND ISNULL(ORG.IsActive, 0) = 1
      AND ISNULL(OD.IsActive, 0) = 1
      AND (@IsFullAccess = 1 OR EXISTS (SELECT 1 FROM @LoginArea LA WHERE LA.AreaOfficeId = OA.AreaOfficeId));

INSERT INTO @PermittedGeo
(
    AreaOfficeId,
    DivisionId,
    DivisionName,
    DistrictId,
    DistrictName,
    ThanaId,
    ThanaName
)
    SELECT DISTINCT
        PA.AreaOfficeId,
        DV.DivisionId,
        DV.DivisionName,
        DS.DistrictId,
        DS.DistrictName,
        TH.ThanaId,
        TH.ThanaName
    FROM @PermittedArea PA
    INNER JOIN dbo.tbl_AreaOfficeWiseDistrictThanaMaster AOWMT WITH (NOLOCK)
        ON PA.AreaOfficeId = AOWMT.AreaOfficeId
    INNER JOIN dbo.tbl_AreaOfficeWiseDistrictThanaDetail AOWDT WITH (NOLOCK)
        ON AOWMT.AreaOfficeWiseDistrictThanaMasterId = AOWDT.AreaOfficeWiseDistrictThanaMasterId
    INNER JOIN dbo.tbl_Geo_Thana TH WITH (NOLOCK)
        ON AOWDT.ThanaId = TH.ThanaId
    INNER JOIN dbo.tbl_Geo_District DS WITH (NOLOCK)
        ON TH.DistrictId = DS.DistrictId
    INNER JOIN dbo.tbl_Geo_Division DV WITH (NOLOCK)
        ON DS.DivisionId = DV.DivisionId
    WHERE ISNULL(TH.IsActive, 0) = 1
      AND ISNULL(DS.IsActive, 0) = 1
      AND ISNULL(DV.IsActive, 0) = 1;
SELECT PP.ProgramId, PP.ProgramName
FROM dbo.tbl_PM_Program PP WITH (NOLOCK)
WHERE ISNULL(PP.IsActive, 0) = 1
  AND
  (
        @LoginUserId IS NULL
        OR @HasProgramFullAccess = 1
        OR EXISTS
        (
            SELECT 1
            FROM dbo.tbl_User_ProgrameDetail PD WITH (NOLOCK)
            WHERE PD.ProgramId = PP.ProgramId
              AND PD.UserId = @LoginUserId
              AND ISNULL(PD.IsActive, 1) = 1
        )
  )
ORDER BY PP.ProgramName;

SELECT DISTINCT DivisionalOfficeId, DivisionalOfficeName
FROM @PermittedArea
ORDER BY DivisionalOfficeName;

SELECT DISTINCT RegionalOfficeId, RegionalOfficeName, DivisionalOfficeId
FROM @PermittedArea
ORDER BY RegionalOfficeName;

SELECT DISTINCT AreaOfficeId, AreaOfficeName, RegionalOfficeId, DivisionalOfficeId
FROM @PermittedArea
ORDER BY AreaOfficeName;

SELECT DISTINCT DivisionId, DivisionName
FROM @PermittedGeo
ORDER BY DivisionName;

SELECT DISTINCT DistrictId, DistrictName, DivisionId, AreaOfficeId
FROM @PermittedGeo
ORDER BY DistrictName;

SELECT DISTINCT ThanaId, ThanaName, DistrictId, DivisionId, AreaOfficeId
FROM @PermittedGeo
ORDER BY ThanaName;";

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataSet? ds = db.GetDataSetByQuery(query, param);
                db.SqlConnectionClose();

                if (ds == null)
                {
                    return model;
                }

                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        model.Programs.Add(new ProviderEnrollmentProgramDropdownDao
                        {
                            ProgramId = GetInt(row, "ProgramId"),
                            ProgramName = GetString(row, "ProgramName")
                        });
                    }
                }

                if (ds.Tables.Count > 1)
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        model.DivisionalOffices.Add(new ProviderEnrollmentDivisionalOfficeDropdownDao
                        {
                            DivisionalOfficeId = GetInt(row, "DivisionalOfficeId"),
                            DivisionalOfficeName = GetString(row, "DivisionalOfficeName")
                        });
                    }
                }

                if (ds.Tables.Count > 2)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        model.RegionalOffices.Add(new ProviderEnrollmentRegionalOfficeDropdownDao
                        {
                            RegionalOfficeId = GetInt(row, "RegionalOfficeId"),
                            RegionalOfficeName = GetString(row, "RegionalOfficeName"),
                            DivisionalOfficeId = GetInt(row, "DivisionalOfficeId")
                        });
                    }
                }

                if (ds.Tables.Count > 3)
                {
                    foreach (DataRow row in ds.Tables[3].Rows)
                    {
                        model.AreaOffices.Add(new ProviderEnrollmentAreaOfficeDropdownDao
                        {
                            AreaOfficeId = GetInt(row, "AreaOfficeId"),
                            AreaOfficeName = GetString(row, "AreaOfficeName"),
                            RegionalOfficeId = GetInt(row, "RegionalOfficeId"),
                            DivisionalOfficeId = GetInt(row, "DivisionalOfficeId")
                        });
                    }
                }

                if (ds.Tables.Count > 4)
                {
                    foreach (DataRow row in ds.Tables[4].Rows)
                    {
                        model.Divisions.Add(new ProviderEnrollmentGeoDivisionDropdownDao
                        {
                            DivisionId = GetInt(row, "DivisionId"),
                            DivisionName = GetString(row, "DivisionName")
                        });
                    }
                }

                if (ds.Tables.Count > 5)
                {
                    foreach (DataRow row in ds.Tables[5].Rows)
                    {
                        model.Districts.Add(new ProviderEnrollmentDistrictDropdownDao
                        {
                            DistrictId = GetInt(row, "DistrictId"),
                            DistrictName = GetString(row, "DistrictName"),
                            DivisionId = GetInt(row, "DivisionId"),
                            AreaOfficeId = GetInt(row, "AreaOfficeId")
                        });
                    }
                }

                if (ds.Tables.Count > 6)
                {
                    foreach (DataRow row in ds.Tables[6].Rows)
                    {
                        model.Thanas.Add(new ProviderEnrollmentThanaDropdownDao
                        {
                            ThanaId = GetInt(row, "ThanaId"),
                            ThanaName = GetString(row, "ThanaName"),
                            DistrictId = GetInt(row, "DistrictId"),
                            DivisionId = GetInt(row, "DivisionId"),
                            AreaOfficeId = GetInt(row, "AreaOfficeId")
                        });
                    }
                }

                return model;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ProviderEnrollmentListDao MapRow(DataRow row)
        {
            var wardOrMarket = row.Table.Columns.Contains("WardOrMarket")
                ? row.Field<string>("WardOrMarket")
                : row.Table.Columns.Contains("WardMarket")
                    ? row.Field<string>("WardMarket")
                    : row.Table.Columns.Contains("WardOrMarketName")
                        ? row.Field<string>("WardOrMarketName")
                        : null;

            var remark = row.Table.Columns.Contains("Remark")
                ? row.Field<string>("Remark")
                : row.Table.Columns.Contains("Remarks")
                    ? row.Field<string>("Remarks")
                    : null;

            return new ProviderEnrollmentListDao
            {
                ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int>("ProviderId") : 0,
                ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? "") : "",
                UserName = row.Table.Columns.Contains("UserName")
                    ? (row.Field<string>("UserName") ?? "")
                    : row.Table.Columns.Contains("LoginName")
                        ? (row.Field<string>("LoginName") ?? "")
                        : "",
                ProgramName = row.Table.Columns.Contains("ProgramName") ? (row.Field<string>("ProgramName") ?? "") : "",
                DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName")
                    ? (row.Field<string>("DivisionalOfficeName") ?? "")
                    : "",
                RegionalOfficeName = row.Table.Columns.Contains("RegionalOfficeName")
                    ? (row.Field<string>("RegionalOfficeName") ?? "")
                    : "",
                AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                    ? (row.Field<string>("AreaOfficeName") ?? "")
                    : "",
                MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? "") : "",
                NID = row.Table.Columns.Contains("NID") ? (row.Field<string>("NID") ?? "") : "",
                Email = row.Table.Columns.Contains("Email") ? (row.Field<string>("Email") ?? "") : "",
                ProviderGroupDescriptionName = row.Table.Columns.Contains("ProviderGroupDescriptionName")
                    ? (row.Field<string>("ProviderGroupDescriptionName") ?? "")
                    : "",
                IsTFOS = row.Table.Columns.Contains("IsTFOS") ? row.Field<bool?>("IsTFOS") : null,
                BasicTrainingDate = row.Table.Columns.Contains("BasicTrainingDate")
                    ? row.Field<DateTime?>("BasicTrainingDate")
                    : null,
                IsTrainingRequired = row.Table.Columns.Contains("IsTrainingRequired")
                    ? row.Field<bool?>("IsTrainingRequired")
                    : null,
                Gender = row.Table.Columns.Contains("Gender") ? (row.Field<string>("Gender") ?? "") : "",
                DateOfBirth = row.Table.Columns.Contains("DateOfBirth") ? row.Field<DateTime?>("DateOfBirth") : null,
                MaritalStatus = row.Table.Columns.Contains("MaritalStatus") ? (row.Field<string>("MaritalStatus") ?? "") : "",
                AcademicQualificationName = row.Table.Columns.Contains("AcademicQualificationName")
                    ? (row.Field<string>("AcademicQualificationName") ?? "")
                    : "",
                ProfessionalQualificationName = row.Table.Columns.Contains("ProfessionalQualificationName")
                    ? (row.Field<string>("ProfessionalQualificationName") ?? "")
                    : "",
                PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? "") : "",
                DivisionName = row.Table.Columns.Contains("DivisionName") ? (row.Field<string>("DivisionName") ?? "") : "",
                DistrictName = row.Table.Columns.Contains("DistrictName") ? (row.Field<string>("DistrictName") ?? "") : "",
                ThanaName = row.Table.Columns.Contains("ThanaName") ? (row.Field<string>("ThanaName") ?? "") : "",
                UnionName = row.Table.Columns.Contains("UnionName") ? (row.Field<string>("UnionName") ?? "") : "",
                UCC = row.Table.Columns.Contains("UCC") ? (row.Field<string>("UCC") ?? "") : "",
                WardOrMarket = wardOrMarket ?? "",
                Remarks = remark ?? "",
                TradeLicense = row.Table.Columns.Contains("TradeLicense") ? (row.Field<string>("TradeLicense") ?? "") : "",
                DoctorTypeName = row.Table.Columns.Contains("DoctorTypeName") ? (row.Field<string>("DoctorTypeName") ?? "") : "",
                IsOGSB = row.Table.Columns.Contains("IsOGSB") ? row.Field<bool?>("IsOGSB") : null,
                FocalPersonName = row.Table.Columns.Contains("FocalPersonName") ? (row.Field<string>("FocalPersonName") ?? "") : "",
                FocalPersonMobileNo = row.Table.Columns.Contains("FocalPersonMobileNo")
                    ? (row.Field<string>("FocalPersonMobileNo") ?? "")
                    : "",
                InstituteNGOAddress = row.Table.Columns.Contains("InstituteNGOAddress")
                    ? (row.Field<string>("InstituteNGOAddress") ?? "")
                    : "",
                InstituteFocalPersonName = row.Table.Columns.Contains("InstituteFocalPersonName")
                    ? (row.Field<string>("InstituteFocalPersonName") ?? "")
                    : "",
                InstituteFocalPersonMobileNo = row.Table.Columns.Contains("InstituteFocalPersonMobileNo")
                    ? (row.Field<string>("InstituteFocalPersonMobileNo") ?? "")
                    : "",
                ApprovalStatus = row.Table.Columns.Contains("ApprovalStatus")
                    ? (Convert.ToString(row["ApprovalStatus"]) ?? "")
                    : "",
                EntryDateTime = row.Table.Columns.Contains("EntryDateTime") ? row.Field<DateTime?>("EntryDateTime") : null,
                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime") ? row.Field<DateTime?>("UpdateDateTime") : null
            };
        }

        private static int GetInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : 0;
        }

        private static string GetString(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToString(row[columnName]) ?? string.Empty
                : string.Empty;
        }

        private static object ToDbNullableString(string? val)
        {
            return string.IsNullOrWhiteSpace(val) ? DBNull.Value : val.Trim();
        }

        public int InsertProviderMaster(ProviderMasterUpdateDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@CreatedAt", DBNull.Value),
                    new SqlParameter("@BasicTrainingDate", (object?)model.BasicTrainingDate ?? DBNull.Value),
                    new SqlParameter("@ProjectId", (object?)model.ProgramId ?? DBNull.Value),
                    new SqlParameter("@ProviderName", ToDbNullableString(model.ProviderName)),
                    new SqlParameter("@MobileNo", ToDbNullableString(model.MobileNo)),
                    new SqlParameter("@GroupTypeId", (object?)model.ProviderGroupDescriptionId ?? DBNull.Value),
                    new SqlParameter("@Address", ToDbNullableString(model.PresentAddress)),
                    new SqlParameter("@TradeLicense", ToDbNullableString(model.TradeLicense)),
                    new SqlParameter("@NID", ToDbNullableString(model.NID)),
                    new SqlParameter("@DoctorTypeId", (object?)model.DoctorTypeId ?? DBNull.Value),
                    new SqlParameter("@TFOS", model.IsTFOS.HasValue ? (model.IsTFOS.Value ? "Yes" : "No") : DBNull.Value),
                    new SqlParameter("@TrainingRequired", model.IsTrainingRequired.HasValue ? (model.IsTrainingRequired.Value ? "Yes" : "No") : DBNull.Value),
                    new SqlParameter("@OGBS", model.IsOGSB.HasValue ? (model.IsOGSB.Value ? "Yes" : "No") : DBNull.Value),
                    new SqlParameter("@FocalPersonName", ToDbNullableString(model.FocalPersonName)),
                    new SqlParameter("@FocalPersonMobileNo", ToDbNullableString(model.FocalPersonMobileNo)),
                    new SqlParameter("@InstituteAddress", ToDbNullableString(model.InstituteNGOAddress)),
                    new SqlParameter("@InstituteFocalPersonName", ToDbNullableString(model.InstituteFocalPersonName)),
                    new SqlParameter("@InstituteFocalPersonMobileNo", ToDbNullableString(model.InstituteFocalPersonMobileNo)),
                    new SqlParameter("@Gender", ToDbNullableString(model.Gender)),
                    new SqlParameter("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value),
                    new SqlParameter("@Email", ToDbNullableString(model.Email)),
                    new SqlParameter("@MaritalStatus", ToDbNullableString(model.MaritalStatus)),
                    new SqlParameter("@MarriageDate", (object?)model.DateOfMarriage ?? DBNull.Value),
                    new SqlParameter("@AcademicId", (object?)model.AcademicQualificationId ?? DBNull.Value),
                    new SqlParameter("@ProfessionalId", (object?)model.ProfessionalQualificationId ?? DBNull.Value),
                    new SqlParameter("@LocationAreaId", DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)model.ThanaId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)model.DistrictId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)model.DivisionId ?? DBNull.Value),
                    new SqlParameter("@UnionName", ToDbNullableString(model.UnionName)),
                    new SqlParameter("@UCC", ToDbNullableString(model.UCC)),
                    new SqlParameter("@WardOrMarket", ToDbNullableString(model.WardOrMarket)),
                    new SqlParameter("@Remarks", ToDbNullableString(model.Remarks)),
                    new SqlParameter("@DocumentTypeValuesJson", ToDbNullableString(model.DocumentTypeValuesJson)),
                    new SqlParameter("@Outlet", ToDbNullableString(model.OutletName)),
                    new SqlParameter("@UserId", currentUserId)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_Enroll_Insert", param);
                db.SqlConnectionClose();

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0]["ProviderId"]);
                }
                return 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool UpdateProviderEnrollment(ProviderMasterUpdateDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderId", model.ProviderId),
                    new SqlParameter("@ProviderName", ToDbNullableString(model.ProviderName)),
                    new SqlParameter("@MobileNo", ToDbNullableString(model.MobileNo)),
                    new SqlParameter("@NID", ToDbNullableString(model.NID)),
                    new SqlParameter("@Email", ToDbNullableString(model.Email)),
                    new SqlParameter("@ProviderGroupDescriptionId", (object?)model.ProviderGroupDescriptionId ?? DBNull.Value),
                    new SqlParameter("@IsTFOS", (object?)model.IsTFOS ?? DBNull.Value),
                    new SqlParameter("@BasicTrainingDate", (object?)model.BasicTrainingDate ?? DBNull.Value),
                    new SqlParameter("@IsTrainingRequired", (object?)model.IsTrainingRequired ?? DBNull.Value),
                    new SqlParameter("@Gender", ToDbNullableString(model.Gender)),
                    new SqlParameter("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value),
                    new SqlParameter("@MaritalStatus", ToDbNullableString(model.MaritalStatus)),
                    new SqlParameter("@DateOfMarriage", (object?)model.DateOfMarriage ?? DBNull.Value),
                    new SqlParameter("@AcademicQualificationId", (object?)model.AcademicQualificationId ?? DBNull.Value),
                    new SqlParameter("@ProfessionalQualificationId", (object?)model.ProfessionalQualificationId ?? DBNull.Value),
                    new SqlParameter("@PresentAddress", ToDbNullableString(model.PresentAddress)),
                    new SqlParameter("@ThanaId", (object?)model.ThanaId ?? DBNull.Value),
                    new SqlParameter("@UnionName", ToDbNullableString(model.UnionName)),
                    new SqlParameter("@UCC", ToDbNullableString(model.UCC)),
                    new SqlParameter("@WardOrMarket", ToDbNullableString(model.WardOrMarket)),
                    new SqlParameter("@Remarks", ToDbNullableString(model.Remarks)),
                    new SqlParameter("@TradeLicense", ToDbNullableString(model.TradeLicense)),
                    new SqlParameter("@DoctorTypeId", (object?)model.DoctorTypeId ?? DBNull.Value),
                    new SqlParameter("@IsOGSB", (object?)model.IsOGSB ?? DBNull.Value),
                    new SqlParameter("@FocalPersonName", ToDbNullableString(model.FocalPersonName)),
                    new SqlParameter("@FocalPersonMobileNo", ToDbNullableString(model.FocalPersonMobileNo)),
                    new SqlParameter("@InstituteNGOAddress", ToDbNullableString(model.InstituteNGOAddress)),
                    new SqlParameter("@InstituteFocalPersonName", ToDbNullableString(model.InstituteFocalPersonName)),
                    new SqlParameter("@InstituteFocalPersonMobileNo", ToDbNullableString(model.InstituteFocalPersonMobileNo)),
                    new SqlParameter("@ProgramId", (object?)model.ProgramId ?? DBNull.Value),
                    new SqlParameter("@Outlet", ToDbNullableString(model.Outlet)),
                    new SqlParameter("@UpdateBy", currentUserId)
                };

                bool ok = db.UpdateData("sp_Provider_Enrollment_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<EPROGRAM.DAO.Entities.ProgramManagement.ProgramDDLDao> GetProgramDDL(int loginUserId)
        {
            var list = new List<EPROGRAM.DAO.Entities.ProgramManagement.ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", loginUserId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_UserWiseProgram_DDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new EPROGRAM.DAO.Entities.ProgramManagement.ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId") && row["ProgramId"] != DBNull.Value
                            ? Convert.ToInt32(row["ProgramId"])
                            : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName") && row["ProgramName"] != DBNull.Value
                            ? Convert.ToString(row["ProgramName"]) ?? string.Empty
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

        public List<EPROGRAM.DAO.Entities.ProgramManagement.AcademicQualificationDao> GetAcademicQualificationDDL()
        {
            var list = new List<EPROGRAM.DAO.Entities.ProgramManagement.AcademicQualificationDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_AcademicQualification_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new EPROGRAM.DAO.Entities.ProgramManagement.AcademicQualificationDao
                    {
                        QualificationId = row.Table.Columns.Contains("QualificationId") && row["QualificationId"] != DBNull.Value
                            ? Convert.ToInt32(row["QualificationId"])
                            : 0,
                        QualificationName = row.Table.Columns.Contains("QualificationName") && row["QualificationName"] != DBNull.Value
                            ? Convert.ToString(row["QualificationName"]) ?? string.Empty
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

        public List<EPROGRAM.DAO.Entities.ProgramManagement.ProfessionalQualificationDao> GetProfessionalQualificationDDL()
        {
            var list = new List<EPROGRAM.DAO.Entities.ProgramManagement.ProfessionalQualificationDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProfessionalQualification_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new EPROGRAM.DAO.Entities.ProgramManagement.ProfessionalQualificationDao
                    {
                        QualificationId = row.Table.Columns.Contains("QualificationId") && row["QualificationId"] != DBNull.Value
                            ? Convert.ToInt32(row["QualificationId"])
                            : 0,
                        QualificationName = row.Table.Columns.Contains("QualificationName") && row["QualificationName"] != DBNull.Value
                            ? Convert.ToString(row["QualificationName"]) ?? string.Empty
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

        public List<ProviderEnrollmentAreaOfficeDropdownDao> GetOfficeAreaDDL()
        {
            var list = new List<ProviderEnrollmentAreaOfficeDropdownDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProviderEnrol_Office_Area_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderEnrollmentAreaOfficeDropdownDao
                    {
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") && row["AreaOfficeId"] != DBNull.Value
                            ? Convert.ToInt32(row["AreaOfficeId"])
                            : 0,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") && row["AreaOfficeName"] != DBNull.Value
                            ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty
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

        public List<object> GetGroupTypesByProgram(int programId)
        {
            var list = new List<object>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", programId)
                };

                DataTable? dt = db.GetDataTable("sp_GetGroupTypeByProgram", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new
                    {
                        GroupTypeId = row.Table.Columns.Contains("GroupTypeId") && row["GroupTypeId"] != DBNull.Value
                            ? Convert.ToInt32(row["GroupTypeId"])
                            : 0,
                        GroupTypeName = row.Table.Columns.Contains("GroupTypeName") && row["GroupTypeName"] != DBNull.Value
                            ? Convert.ToString(row["GroupTypeName"]) ?? string.Empty
                            : string.Empty,
                        GroupType = row.Table.Columns.Contains("GroupType") && row["GroupType"] != DBNull.Value
                            ? Convert.ToString(row["GroupType"]) ?? string.Empty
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

        public ProviderMasterListDao? GetById(int providerId)
        {
            if (providerId <= 0)
                return null;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderId", providerId)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_Enrollment_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapMasterRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ProviderMasterListDao MapMasterRow(DataRow row)
        {
            var wardOrMarket = row.Table.Columns.Contains("WardOrMarket")
                ? row.Field<string>("WardOrMarket")
                : row.Table.Columns.Contains("WardMarket")
                    ? row.Field<string>("WardMarket")
                    : row.Table.Columns.Contains("WardOrMarketName")
                        ? row.Field<string>("WardOrMarketName")
                        : null;

            var outlet = row.Table.Columns.Contains("Outlet")
                ? row.Field<string>("Outlet")
                : row.Table.Columns.Contains("OutletName")
                    ? row.Field<string>("OutletName")
                    : null;

            var remark = row.Table.Columns.Contains("Remark")
                ? row.Field<string>("Remark")
                : row.Table.Columns.Contains("Remarks")
                    ? row.Field<string>("Remarks")
                    : null;

            return new ProviderMasterListDao
            {
                ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int>("ProviderId") : 0,
                ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (row.Field<string>("ProviderCode") ?? "") : "",
                ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? "") : "",
                MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? "") : "",

                ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int?>("ProgramId") : null,
                ProgramName = row.Table.Columns.Contains("ProgramName") ? (row.Field<string>("ProgramName") ?? "") : "",
                AssignIn = row.Table.Columns.Contains("AssignIn") ? (row.Field<string>("AssignIn") ?? "") : "",
                AssignInUser = row.Table.Columns.Contains("AssignInUser") ? (row.Field<string>("AssignInUser") ?? "") : "",

                BasicTrainingDate = row.Table.Columns.Contains("BasicTrainingDate")
                    ? row.Field<DateTime?>("BasicTrainingDate")
                    : null,
                ProviderGroupDescriptionId = row.Table.Columns.Contains("ProviderGroupDescriptionId") ? row.Field<int?>("ProviderGroupDescriptionId") : null,
                GroupType = row.Table.Columns.Contains("GroupType") ? (row.Field<string>("GroupType") ?? "") : "",

                PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? "") : "",
                TradeLicense = row.Table.Columns.Contains("TradeLicense") ? (row.Field<string>("TradeLicense") ?? "") : "",
                NID = row.Table.Columns.Contains("NID") ? (row.Field<string>("NID") ?? "") : "",

                DoctorTypeId = row.Table.Columns.Contains("DoctorTypeId") ? row.Field<int?>("DoctorTypeId") : null,
                DoctorTypeName = row.Table.Columns.Contains("DoctorTypeName") ? (row.Field<string>("DoctorTypeName") ?? "") : "",

                IsTFOS = row.Table.Columns.Contains("IsTFOS") ? row.Field<bool?>("IsTFOS") : null,
                IsTrainingRequired = row.Table.Columns.Contains("IsTrainingRequired") ? row.Field<bool?>("IsTrainingRequired") : null,
                IsOGSB = row.Table.Columns.Contains("IsOGSB") ? row.Field<bool?>("IsOGSB") : null,

                FocalPersonName = row.Table.Columns.Contains("FocalPersonName") ? (row.Field<string>("FocalPersonName") ?? "") : "",
                FocalPersonMobileNo = row.Table.Columns.Contains("FocalPersonMobileNo") ? (row.Field<string>("FocalPersonMobileNo") ?? "") : "",

                InstituteNGOAddress = row.Table.Columns.Contains("InstituteNGOAddress") ? (row.Field<string>("InstituteNGOAddress") ?? "") : "",
                InstituteFocalPersonName = row.Table.Columns.Contains("InstituteFocalPersonName") ? (row.Field<string>("InstituteFocalPersonName") ?? "") : "",
                InstituteFocalPersonMobileNo = row.Table.Columns.Contains("InstituteFocalPersonMobileNo")
                    ? (row.Field<string>("InstituteFocalPersonMobileNo") ?? "")
                    : "",

                Gender = row.Table.Columns.Contains("Gender") ? (row.Field<string>("Gender") ?? "") : "",
                DateOfBirth = row.Table.Columns.Contains("DateOfBirth") ? row.Field<DateTime?>("DateOfBirth") : null,
                Email = row.Table.Columns.Contains("Email") ? (row.Field<string>("Email") ?? "") : "",
                MaritalStatus = row.Table.Columns.Contains("MaritalStatus") ? (row.Field<string>("MaritalStatus") ?? "") : "",
                DateOfMarriage = row.Table.Columns.Contains("DateOfMarriage") ? row.Field<DateTime?>("DateOfMarriage") : null,

                AcademicQualificationId = row.Table.Columns.Contains("AcademicQualificationId")
                    ? row.Field<int?>("AcademicQualificationId")
                    : null,
                AcademicQualificationName = row.Table.Columns.Contains("AcademicQualificationName")
                    ? (row.Field<string>("AcademicQualificationName") ?? "")
                    : "",
                ProfessionalQualificationId = row.Table.Columns.Contains("ProfessionalQualificationId")
                    ? row.Field<int?>("ProfessionalQualificationId")
                    : null,
                ProfessionalQualificationName = row.Table.Columns.Contains("ProfessionalQualificationName")
                    ? (row.Field<string>("ProfessionalQualificationName") ?? "")
                    : "",

                DivisionId = row.Table.Columns.Contains("DivisionId") ? row.Field<int?>("DivisionId") : null,
                DistrictId = row.Table.Columns.Contains("DistrictId") ? row.Field<int?>("DistrictId") : null,
                ThanaId = row.Table.Columns.Contains("ThanaId") ? row.Field<int?>("ThanaId") : null,
                UnionId = row.Table.Columns.Contains("UnionId") ? row.Field<int?>("UnionId") : null,

                DivisionName = row.Table.Columns.Contains("DivisionName") ? (row.Field<string>("DivisionName") ?? "") : "",
                DistrictName = row.Table.Columns.Contains("DistrictName") ? (row.Field<string>("DistrictName") ?? "") : "",
                ThanaName = row.Table.Columns.Contains("ThanaName") ? (row.Field<string>("ThanaName") ?? "") : "",
                UnionName = row.Table.Columns.Contains("UnionName") ? (row.Field<string>("UnionName") ?? "") : "",
                UCC = row.Table.Columns.Contains("UCC") ? (row.Field<string>("UCC") ?? "") : "",

                DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName")
                    ? (row.Field<string>("DivisionalOfficeName") ?? "")
                    : "",
                RegionalOfficeName = row.Table.Columns.Contains("RegionalOfficeName")
                    ? (row.Field<string>("RegionalOfficeName") ?? "")
                    : "",
                AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") && row["AreaOfficeName"] != DBNull.Value ? Convert.ToString(row["AreaOfficeName"]) ?? string.Empty : string.Empty,
                UserId = row.Table.Columns.Contains("UserId") ? row.Field<int?>("UserId") : null,
                UserName = row.Table.Columns.Contains("UserName") ? (row.Field<string>("UserName") ?? "") : "",

                Outlet = outlet ?? "",
                WardOrMarket = wardOrMarket ?? "",
                Remark = remark ?? "",
                ApprovalStatus = GetApprovalStatus(row),
                IsDropout = row.Table.Columns.Contains("IsDropout") && (row.Field<bool?>("IsDropout") ?? false),
                IsActive = row.Table.Columns.Contains("IsActive") && (row.Field<bool?>("IsActive") ?? false),
            };
        }

        private byte? GetApprovalStatus(DataRow row)
        {
            if (!row.Table.Columns.Contains("ApprovalStatus"))
                return null;

            var value = row["ApprovalStatus"];
            if (value == DBNull.Value)
                return null;

            if (value is byte b)
                return b;

            if (value is int i)
                return (byte)i;

            if (byte.TryParse(Convert.ToString(value), out var parsed))
                return parsed;

            return null;
        }
    }
}


