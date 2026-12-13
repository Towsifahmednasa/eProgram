using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.Json;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProviderMasterRepository
    {
        public (List<ProviderMasterListDao> Rows, int Total) GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null,
            DateTime? approvalFromDate = null,
            DateTime? approvalToDate = null)
        {
            var list = new List<ProviderMasterListDao>();
            int total = 0;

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
                    new SqlParameter("@ApprovalFromDate", (object?)approvalFromDate ?? DBNull.Value),
                    new SqlParameter("@ApprovalToDate", (object?)approvalToDate ?? DBNull.Value),
                    new SqlParameter("@IsActive", (object?)isActive ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@PageNo", pageNo),
                    new SqlParameter("@PageSize", pageSize),
                    new SqlParameter("@IsExport", isExport),
                    new SqlParameter("@SearchText", (object?)searchText ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_Master_GetList", param);
                if (dt == null || dt.Rows.Count == 0)
                {
                    db.SqlConnectionClose();
                    return (list, 0);
                }

                // TotalCount may not be returned by the SP
                if (dt.Columns.Contains("TotalCount"))
                    total = Convert.ToInt32(dt.Rows[0]["TotalCount"]);
                else
                    total = dt.Rows.Count;

                foreach (DataRow row in dt.Rows)
                {
                    var item = MapRow(row);
                    list.Add(item);
                }

                db.SqlConnectionClose();

                return (list, total);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ApprovedProviderWithCodeDao> GetApprovedProvidersWithCode()
        {
            var list = new List<ApprovedProviderWithCodeDao>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Provider_Master_GetList");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)                   
                    list.Add(MapApprovedRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<GeoThanaDao> GetThanaDDL()
        {
            var list = new List<GeoThanaDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("sp_Provider_Thana_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();
                if (dt == null || dt.Rows.Count == 0)
                    return list;
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new GeoThanaDao
                    {
                        ThanaId = row.Table.Columns.Contains("ThanaId") && row["ThanaId"] != DBNull.Value ? Convert.ToInt32(row["ThanaId"]) : 0,
                        ThanaName = row.Table.Columns.Contains("ThanaName") ? Convert.ToString(row["ThanaName"]) ?? string.Empty : string.Empty,
                        DivisionName = row.Table.Columns.Contains("DivisionName") ? Convert.ToString(row["DivisionName"]) ?? string.Empty : string.Empty,
                        DistrictName = row.Table.Columns.Contains("DistrictName") ? Convert.ToString(row["DistrictName"]) ?? string.Empty : string.Empty,
                        DivisionId = row.Table.Columns.Contains("DivisionId") && row["DivisionId"] != DBNull.Value ? Convert.ToInt32(row["DivisionId"]) : 0,
                        DistrictId = row.Table.Columns.Contains("DistrictId") && row["DistrictId"] != DBNull.Value ? Convert.ToInt32(row["DistrictId"]) : 0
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

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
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
                    return model;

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

        public List<ProviderDoctorTypeDDLDao> GetDoctorTypeDDL()
        {
            var list = new List<ProviderDoctorTypeDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_WebAPI_ProviderDoctorTypeList");
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderDoctorTypeDDLDao
                    {
                        DoctorTypeId = row.Table.Columns.Contains("DoctorTypeId") && row["DoctorTypeId"] != DBNull.Value
                            ? Convert.ToInt32(row["DoctorTypeId"])
                            : 0,
                        DoctorTypeName = row.Table.Columns.Contains("DoctorTypeName")
                            ? Convert.ToString(row["DoctorTypeName"]) ?? string.Empty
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

        private static readonly JsonSerializerOptions CamelCaseJsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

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

                DataTable? dt = db.GetDataTable("sp_Provider_Master_GetById", param);
                if (dt == null || dt.Rows.Count == 0)
                {
                    db.SqlConnectionClose();
                    return null;
                }

                var provider = MapRow(dt.Rows[0]);
                provider.OutletDetails = GetOutletDetailsByProviderId(providerId, db);
                db.SqlConnectionClose();
                return provider;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProviderOutletDetailDao> GetOutletDetailsByProviderId(int providerId, DataAccessManager? existingDb = null)
        {
            var list = new List<ProviderOutletDetailDao>();
            if (providerId <= 0)
                return list;

            bool ownsConnection = existingDb == null;
            var db = existingDb ?? new DataAccessManager();
            if (ownsConnection)
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderId", providerId)
                };

                DataTable? dt = db.GetDataTable("sp_ProviderOutlet_Detail_GetByProviderId", param);
                if (ownsConnection)
                    db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderOutletDetailDao
                    {
                        ProviderOutletDetailId = GetInt(row, "ProviderOutletDetailId"),
                        ProviderId = GetInt(row, "ProviderId"),
                        OutletCode = GetString(row, "OutletCode").Trim(),
                        OutletName = GetString(row, "OutletName").Trim(),
                        OutletMarketName = GetString(row, "OutletMarketName").Trim(),
                        DivisionName = GetString(row, "DivisionName").Trim(),
                        DistrictName = GetString(row, "DistrictName").Trim(),
                        ThanaName = GetString(row, "ThanaName").Trim(),
                        OutletMobileNo = GetString(row, "OutletMobileNo").Trim(),
                        CreatedAt = row.Table.Columns.Contains("CreatedAt") && row["CreatedAt"] != DBNull.Value
                            ? Convert.ToDateTime(row["CreatedAt"])
                            : null,
                        CreatedByUserId = row.Table.Columns.Contains("CreatedByUserId") && row["CreatedByUserId"] != DBNull.Value
                            ? Convert.ToInt32(row["CreatedByUserId"])
                            : null,
                        UpdatedAt = row.Table.Columns.Contains("UpdatedAt") && row["UpdatedAt"] != DBNull.Value
                            ? Convert.ToDateTime(row["UpdatedAt"])
                            : null,
                        UpdatedByUserId = row.Table.Columns.Contains("UpdatedByUserId") && row["UpdatedByUserId"] != DBNull.Value
                            ? Convert.ToInt32(row["UpdatedByUserId"])
                            : null
                    });
                }

                return list;
            }
            catch
            {
                if (ownsConnection)
                    db.SqlConnectionClose(true);
                throw;
            }
        }

        private static List<ProviderOutletDetailDao>? NormalizeOutletDetails(List<ProviderOutletDetailDao>? items)
        {
            if (items == null)
                return null;

            var normalized = new List<ProviderOutletDetailDao>();
            var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var seenIds = new HashSet<int>();

            foreach (var item in items)
            {
                if (item == null) continue;

                int detailId = item.ProviderOutletDetailId > 0 && seenIds.Add(item.ProviderOutletDetailId)
                    ? item.ProviderOutletDetailId
                    : 0;

                var cleaned = new ProviderOutletDetailDao
                {
                    ProviderOutletDetailId = detailId,
                    OutletCode = (item.OutletCode ?? string.Empty).Trim(),
                    OutletName = (item.OutletName ?? string.Empty).Trim(),
                    OutletMarketName = (item.OutletMarketName ?? string.Empty).Trim(),
                    DivisionName = (item.DivisionName ?? string.Empty).Trim(),
                    DistrictName = (item.DistrictName ?? string.Empty).Trim(),
                    ThanaName = (item.ThanaName ?? string.Empty).Trim(),
                    OutletMobileNo = (item.OutletMobileNo ?? string.Empty).Trim()
                };

                if (string.IsNullOrEmpty(cleaned.OutletName) && string.IsNullOrEmpty(cleaned.OutletMarketName))
                    continue;

                string key = string.Join("|",
                    cleaned.OutletCode,
                    cleaned.OutletName,
                    cleaned.OutletMarketName,
                    cleaned.OutletMobileNo,
                    cleaned.ThanaName);

                if (seenKeys.Add(key))
                    normalized.Add(cleaned);
            }

            return normalized;
        }

        public bool UpdateProviderMaster(ProviderMasterUpdateDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var normalizedOutlets = NormalizeOutletDetails(model.OutletDetails);
                string? outletDetailsJson = normalizedOutlets != null
                    ? JsonSerializer.Serialize(normalizedOutlets, CamelCaseJsonOptions)
                    : null;

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProviderId", model.ProviderId),
                    new SqlParameter("@ProviderName", ToDbNullableString(model.ProviderName)),
                    new SqlParameter("@BasicTrainingDate", (object?)model.BasicTrainingDate ?? DBNull.Value),
                    new SqlParameter("@MobileNo", ToDbNullableString(model.MobileNo)),
                    new SqlParameter("@ProgramId", (object?)model.ProgramId ?? DBNull.Value),
                    new SqlParameter("@PresentAddress", ToDbNullableString(model.PresentAddress)),
                    new SqlParameter("@TradeLicense", ToDbNullableString(model.TradeLicense)),
                    new SqlParameter("@NID", ToDbNullableString(model.NID)),
                    new SqlParameter("@DoctorTypeId", (object?)model.DoctorTypeId ?? DBNull.Value),
                    new SqlParameter("@IsTFOS", (object?)model.IsTFOS ?? DBNull.Value),
                    new SqlParameter("@FocalPersonName", ToDbNullableString(model.FocalPersonName)),
                    new SqlParameter("@FocalPersonMobileNo", ToDbNullableString(model.FocalPersonMobileNo)),
                    new SqlParameter("@InstituteNGOAddress", ToDbNullableString(model.InstituteNGOAddress)),
                    new SqlParameter("@InstituteFocalPersonName", ToDbNullableString(model.InstituteFocalPersonName)),
                    new SqlParameter("@InstituteFocalPersonMobileNo", ToDbNullableString(model.InstituteFocalPersonMobileNo)),
                    new SqlParameter("@Gender", ToDbNullableString(model.Gender)),
                    new SqlParameter("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value),
                    new SqlParameter("@Email", ToDbNullableString(model.Email)),
                    new SqlParameter("@MaritalStatus", ToDbNullableString(model.MaritalStatus)),
                    new SqlParameter("@AcademicQualificationId", (object?)model.AcademicQualificationId ?? DBNull.Value),
                    new SqlParameter("@ProfessionalQualificationId", (object?)model.ProfessionalQualificationId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)model.ThanaId ?? DBNull.Value),
                    new SqlParameter("@UnionName", ToDbNullableString(model.UnionName)),
                    new SqlParameter("@UCC", ToDbNullableString(model.UCC)),
                    new SqlParameter("@Outlet", ToDbNullableString(model.Outlet)),
                    new SqlParameter("@WardOrMarket", ToDbNullableString(model.WardOrMarket)),
                    new SqlParameter("@Remarks", ToDbNullableString(model.Remarks)),
                    new SqlParameter("@IsActive", (object?)model.IsActive ?? DBNull.Value),
                    new SqlParameter("@UpdateBy", currentUserId),
                    new SqlParameter("@OutletDetailsJson", (object?)outletDetailsJson ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_Provider_Master_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ApprovedProviderWithCodeDao> GetApprovedProvidersWithCodeByProgramId(int programId)
        {
            var list = new List<ApprovedProviderWithCodeDao>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", programId)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_Master_GetList_ByProgramId", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)                   
                    list.Add(MapApprovedRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ApprovedProviderWithCodeDao> GetApprovedProvidersWithCodeByProgramAndAreaOffice(int programId, int? areaOfficeId)
        {
            var list = new List<ApprovedProviderWithCodeDao>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", programId),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_Master_GetByProgramAreaOffice", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapApprovedRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SaveExcelUpload(List<ProviderUploadRowDao> rows, int? entryBy, out int insertedCount)
        {
            insertedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var table = BuildUploadTable(rows);
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured)
                    {
                        TypeName = "dbo.ProviderMasterUploadType_Update_v2",
                        Value = table
                    },
                    new SqlParameter("@EntryBy", (object?)entryBy ?? DBNull.Value),
                    new SqlParameter("@InsertedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_Provider_Master_ExcelUpload_Save", param);
                db.SqlConnectionClose();

                if (param[2].Value != DBNull.Value)
                    insertedCount = Convert.ToInt32(param[2].Value);

                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool UpdateExcelUpload(List<ProviderUploadRowDao> rows, int? updateBy, out int updatedCount)
        {
            updatedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var table = BuildUpdateTable(rows);
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured)
                    {
                        TypeName = "dbo.ProviderMasterUploadType_Update_v2",
                        Value = table
                    },
                    new SqlParameter("@UpdateBy", (object?)updateBy ?? DBNull.Value),
                    new SqlParameter("@UpdatedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_Provider_Master_ExcelUpload_Update", param);
                db.SqlConnectionClose();

                if (param[2].Value != DBNull.Value)
                    updatedCount = Convert.ToInt32(param[2].Value);

                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public (HashSet<string> Mobiles, HashSet<string> ProviderCodes) GetExistingMobilesAndCodes(
            IEnumerable<string> mobiles,
            IEnumerable<string> providerCodes)
        {
            var mobileList = mobiles
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var codeList = providerCodes
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var existingMobiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var existingCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (mobileList.Count == 0 && codeList.Count == 0)
                return (existingMobiles, existingCodes);

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>();
                var whereParts = new List<string>();

                if (mobileList.Count > 0)
                {
                    var mobileParams = new List<string>();
                    for (int i = 0; i < mobileList.Count; i++)
                    {
                        var paramName = "@m" + i;
                        mobileParams.Add(paramName);
                        parameters.Add(new SqlParameter(paramName, mobileList[i]));
                    }
                    whereParts.Add("MobileNo IN (" + string.Join(", ", mobileParams) + ")");
                }

                if (codeList.Count > 0)
                {
                    var codeParams = new List<string>();
                    for (int i = 0; i < codeList.Count; i++)
                    {
                        var paramName = "@c" + i;
                        codeParams.Add(paramName);
                        parameters.Add(new SqlParameter(paramName, codeList[i]));
                    }
                    whereParts.Add("ProviderCode IN (" + string.Join(", ", codeParams) + ")");
                }

                var sql = "SELECT ProviderCode, MobileNo FROM dbo.tbl_Provider_Master WHERE " +
                          string.Join(" OR ", whereParts);

                DataTable? dt = db.GetDataTableByQuery(sql, parameters);
                db.SqlConnectionClose();

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        var mobile = row["MobileNo"]?.ToString();
                        var code = row["ProviderCode"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(mobile)) existingMobiles.Add(mobile.Trim());
                        if (!string.IsNullOrWhiteSpace(code)) existingCodes.Add(code.Trim());
                    }
                }

                return (existingMobiles, existingCodes);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public Dictionary<string, int> GetProviderIdsByMobiles(IEnumerable<string> mobiles)
        {
            var mobileList = mobiles
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (mobileList.Count == 0)
                return result;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>();
                var mobileParams = new List<string>();

                for (int i = 0; i < mobileList.Count; i++)
                {
                    var paramName = "@m" + i;
                    mobileParams.Add(paramName);
                    parameters.Add(new SqlParameter(paramName, mobileList[i]));
                }

                var sql = "SELECT ProviderId, MobileNo FROM dbo.tbl_Provider_Master WHERE MobileNo IN (" +
                          string.Join(", ", mobileParams) + ")";

                DataTable? dt = db.GetDataTableByQuery(sql, parameters);
                db.SqlConnectionClose();

                if (dt == null) return result;

                foreach (DataRow row in dt.Rows)
                {
                    var mobile = row["MobileNo"]?.ToString();
                    if (string.IsNullOrWhiteSpace(mobile)) continue;

                    int providerId = 0;
                    if (row["ProviderId"] != DBNull.Value)
                        providerId = Convert.ToInt32(row["ProviderId"]);

                    if (providerId > 0 && !result.ContainsKey(mobile.Trim()))
                        result[mobile.Trim()] = providerId;
                }

                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private DataTable BuildUploadTable(List<ProviderUploadRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("ProgramCode", typeof(string));
            table.Columns.Add("ProviderCode", typeof(string));
            table.Columns.Add("ProviderName", typeof(string));
            table.Columns.Add("MobileNo", typeof(string));
            table.Columns.Add("NID", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("DescriptionCode", typeof(string));
            table.Columns.Add("BasicTrainingDate", typeof(DateTime));
            table.Columns.Add("DoctorType", typeof(string));
            table.Columns.Add("IsTFOS", typeof(bool));
            table.Columns.Add("IsOGSB", typeof(bool));
            table.Columns.Add("Gender", typeof(string));
            table.Columns.Add("DateOfBirth", typeof(DateTime));
            table.Columns.Add("MaritalStatus", typeof(string));
            table.Columns.Add("DateOfMarriage", typeof(DateTime));
            table.Columns.Add("PresentAddress", typeof(string));
            table.Columns.Add("ThanaCode", typeof(string));
            table.Columns.Add("UnionName", typeof(string));
            table.Columns.Add("Outlet", typeof(string));
            table.Columns.Add("WardOrMarket", typeof(string));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("TradeLicense", typeof(string));
            table.Columns.Add("FocalPersonName", typeof(string));
            table.Columns.Add("FocalPersonMobileNo", typeof(string));
            table.Columns.Add("LoginName", typeof(string));
            table.Columns.Add("Latitude", typeof(decimal));
            table.Columns.Add("Longitude", typeof(decimal));
            table.Columns.Add("UpdateDateTime", typeof(DateTime));
            table.Columns.Add("IsActive", typeof(bool));



            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["ProgramCode"] = row.ProgramCode ?? "";
                dr["ProviderCode"] = row.ProviderCode ?? "";
                dr["ProviderName"] = row.ProviderName ?? "";
                dr["MobileNo"] = row.MobileNo ?? "";
                dr["NID"] = row.NID ?? "";
                dr["Email"] = row.Email ?? "";
                dr["DescriptionCode"] = row.DescriptionCode ?? "";
                dr["BasicTrainingDate"] = row.BasicTrainingDate.HasValue ? row.BasicTrainingDate.Value : DBNull.Value;
                dr["DoctorType"] = row.DoctorType ?? "";
                dr["IsTFOS"] = row.IsTFOS.HasValue ? row.IsTFOS.Value : DBNull.Value;
                dr["IsOGSB"] = row.IsOGSB.HasValue ? row.IsOGSB.Value : DBNull.Value;
                dr["Gender"] = row.Gender ?? "";
                dr["DateOfBirth"] = row.DateOfBirth.HasValue ? row.DateOfBirth.Value : DBNull.Value;
                dr["MaritalStatus"] = row.MaritalStatus ?? "";
                dr["DateOfMarriage"] = row.DateOfMarriage.HasValue ? row.DateOfMarriage.Value : DBNull.Value;
                dr["PresentAddress"] = row.PresentAddress ?? "";
                dr["ThanaCode"] = row.ThanaCode ?? "";
                dr["UnionName"] = row.UnionName ?? "";
                dr["Outlet"] = row.Outlet ?? "";
                dr["WardOrMarket"] = row.WardOrMarket ?? "";
                dr["Remarks"] = row.Remarks ?? "";
                dr["TradeLicense"] = row.TradeLicense ?? "";
                dr["FocalPersonName"] = row.FocalPersonName ?? "";
                dr["FocalPersonMobileNo"] = row.FocalPersonMobileNo ?? "";
                dr["LoginName"] = row.LoginName ?? "";
                dr["Latitude"] = row.Latitude.HasValue ? row.Latitude.Value : DBNull.Value;
                dr["Longitude"] = row.Longitude.HasValue ? row.Longitude.Value : DBNull.Value;
                dr["UpdateDateTime"] = row.UpdateDateTime.HasValue ? row.UpdateDateTime.Value : DBNull.Value;
                dr["IsActive"] = row.IsActive.HasValue ? row.IsActive.Value : DBNull.Value;
                table.Rows.Add(dr);
            }

            return table;
        }

        private DataTable BuildUpdateTable(List<ProviderUploadRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("ProgramCode", typeof(string));
            table.Columns.Add("ProviderCode", typeof(string));
            table.Columns.Add("ProviderName", typeof(string));
            table.Columns.Add("MobileNo", typeof(string));
            table.Columns.Add("NID", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("DescriptionCode", typeof(string));
            table.Columns.Add("BasicTrainingDate", typeof(DateTime));
            table.Columns.Add("DoctorType", typeof(string));
            table.Columns.Add("IsTFOS", typeof(bool));
            table.Columns.Add("IsOGSB", typeof(bool));
            table.Columns.Add("Gender", typeof(string));
            table.Columns.Add("DateOfBirth", typeof(DateTime));
            table.Columns.Add("MaritalStatus", typeof(string));
            table.Columns.Add("DateOfMarriage", typeof(DateTime));
            table.Columns.Add("PresentAddress", typeof(string));
            table.Columns.Add("ThanaCode", typeof(string));
            table.Columns.Add("UnionName", typeof(string));
            table.Columns.Add("Outlet", typeof(string));
            table.Columns.Add("WardOrMarket", typeof(string));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("TradeLicense", typeof(string));
            table.Columns.Add("FocalPersonName", typeof(string));
            table.Columns.Add("FocalPersonMobileNo", typeof(string));
            table.Columns.Add("LoginName", typeof(string));
            table.Columns.Add("Latitude", typeof(decimal));
            table.Columns.Add("Longitude", typeof(decimal));
            table.Columns.Add("UpdateDateTime", typeof(DateTime));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["ProgramCode"] = ToDbNullableString(row.ProgramCode);
                dr["ProviderCode"] = ToDbNullableString(row.ProviderCode);
                dr["ProviderName"] = ToDbNullableString(row.ProviderName);
                dr["MobileNo"] = ToDbNullableString(row.MobileNo);
                dr["NID"] = ToDbNullableString(row.NID);
                dr["Email"] = ToDbNullableString(row.Email);
                dr["DescriptionCode"] = ToDbNullableString(row.DescriptionCode);
                dr["BasicTrainingDate"] = row.BasicTrainingDate.HasValue ? row.BasicTrainingDate.Value : DBNull.Value;
                dr["DoctorType"] = ToDbNullableString(row.DoctorType);
                dr["IsTFOS"] = row.IsTFOS.HasValue ? row.IsTFOS.Value : DBNull.Value;
                dr["IsOGSB"] = row.IsOGSB.HasValue ? row.IsOGSB.Value : DBNull.Value;
                dr["Gender"] = ToDbNullableString(row.Gender);
                dr["DateOfBirth"] = row.DateOfBirth.HasValue ? row.DateOfBirth.Value : DBNull.Value;
                dr["MaritalStatus"] = ToDbNullableString(row.MaritalStatus);
                dr["DateOfMarriage"] = row.DateOfMarriage.HasValue ? row.DateOfMarriage.Value : DBNull.Value;
                dr["PresentAddress"] = ToDbNullableString(row.PresentAddress);
                dr["ThanaCode"] = ToDbNullableString(row.ThanaCode);
                dr["UnionName"] = ToDbNullableString(row.UnionName);
                dr["Outlet"] = ToDbNullableString(row.Outlet);
                dr["WardOrMarket"] = ToDbNullableString(row.WardOrMarket);
                dr["Remarks"] = ToDbNullableString(row.Remarks);
                dr["TradeLicense"] = ToDbNullableString(row.TradeLicense);
                dr["FocalPersonName"] = ToDbNullableString(row.FocalPersonName);
                dr["FocalPersonMobileNo"] = ToDbNullableString(row.FocalPersonMobileNo);
                dr["LoginName"] = ToDbNullableString(row.LoginName);
                dr["Latitude"] = row.Latitude.HasValue ? row.Latitude.Value : DBNull.Value;
                dr["Longitude"] = row.Longitude.HasValue ? row.Longitude.Value : DBNull.Value;
                dr["UpdateDateTime"] = row.UpdateDateTime.HasValue ? row.UpdateDateTime.Value : DBNull.Value;
                dr["IsActive"] = row.IsActive.HasValue ? row.IsActive.Value : DBNull.Value;
                table.Rows.Add(dr);
            }

            return table;
        }

        private static object ToDbNullableString(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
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

        private ProviderMasterListDao MapRow(DataRow row)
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
                AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") ? (row.Field<string>("AreaOfficeName") ?? "") : "",
                UserId = row.Table.Columns.Contains("UserId") ? row.Field<int?>("UserId") : null,
                UserName = row.Table.Columns.Contains("UserName") ? (row.Field<string>("UserName") ?? "") : "",

                Outlet = outlet ?? "",
                WardOrMarket = wardOrMarket ?? "",
                Latitude = row.Table.Columns.Contains("Latitude") ? (row.Field<string>("Latitude") ?? "") : "",
                Longitude = row.Table.Columns.Contains("Longitude") ? (row.Field<string>("Longitude") ?? "") : "",
                Remark = remark ?? "",
                ApprovalDate = row.Table.Columns.Contains("ApprovalDate") ? row.Field<DateTime?>("ApprovalDate") : null,
                ApprovalStatus = GetApprovalStatus(row),
                IsDropout = row.Table.Columns.Contains("IsDropout") && (row.Field<bool?>("IsDropout") ?? false),
                IsActive = row.Table.Columns.Contains("IsActive") && (row.Field<bool?>("IsActive") ?? false),
            };
        }

        private ApprovedProviderWithCodeDao MapApprovedRow(DataRow row)
        {
            return new ApprovedProviderWithCodeDao
            {
                ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int?>("ProviderId") ?? 0 : 0,
                ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (row.Field<string>("ProviderCode") ?? "") : "",
                ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? "") : "",
                MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? "") : "",
                PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? "") : "",
                ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int?>("ProgramId") : null,
                ProgramName = row.Table.Columns.Contains("ProgramName") ? (row.Field<string>("ProgramName") ?? "") : "",
                ThanaName = row.Table.Columns.Contains("ThanaName") ? (row.Field<string>("ThanaName") ?? "") : "",
                DistrictName = row.Table.Columns.Contains("DistrictName") ? (row.Field<string>("DistrictName") ?? "") : "",
                DivisionName = row.Table.Columns.Contains("DivisionName") ? (row.Field<string>("DivisionName") ?? "") : "",
            };
        }

        private bool IsApprovedRow(DataRow row)
        {
            var approval = GetApprovalStatus(row);
            if (approval.HasValue)
                return approval.Value == 1;

            string? text = null;
            if (row.Table.Columns.Contains("ApprovalStatusText"))
                text = Convert.ToString(row["ApprovalStatusText"]);
            else if (row.Table.Columns.Contains("ApprovalStatusValue"))
                text = Convert.ToString(row["ApprovalStatusValue"]);

            if (string.IsNullOrWhiteSpace(text))
                return !row.Table.Columns.Contains("ApprovalStatus")
                    && !row.Table.Columns.Contains("ApprovalStatusText")
                    && !row.Table.Columns.Contains("ApprovalStatusValue");

            if (byte.TryParse(text.Trim(), out var numeric))
                return numeric == 1;

            return text.IndexOf("approved", StringComparison.OrdinalIgnoreCase) >= 0;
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


