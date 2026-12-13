USE [EPROGRAMDB_SMC];
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_GET_ProviderList_CheckList_Submission_Report]
(
      @FromDate             DATE = NULL
    , @ToDate               DATE = NULL
    , @ProgramId            INT  = NULL
    , @SetId                INT  = NULL
    , @DivisionalOfficeId   INT  = NULL
    , @RegionalOfficeId     INT  = NULL
    , @AreaOfficeId         INT  = NULL
    , @DivisionId           INT  = NULL
    , @DistrictId           INT  = NULL
    , @ThanaId              INT  = NULL
    , @UserId               INT  = NULL
    , @VisitType            NVARCHAR(20) = N'Visited'
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NormalizedVisitType NVARCHAR(20) = LTRIM(RTRIM(ISNULL(@VisitType, N'Visited')));

    IF @NormalizedVisitType IN (N'NonVisit', N'Non-Visit', N'Non Visit')
    BEGIN
        SELECT
              SubmissionId         = 0
            , PRO.ProviderId
            , AreaOfficeName       = COALESCE(AO_U.AreaOfficeName, AO_TH.AreaOfficeName)
            , PRO.ProviderCode
            , PRO.ProviderName
            , Division             = DV.DivisionName
            , District             = DS.DistrictName
            , Upazila              = TH.ThanaName
            , UnionName            = PRO.UnionName
            , PRO.WardOrMarket
            , PRO.PresentAddress
            , PRO.Outlet
            , PRO.MobileNo
            , UserName             = AU.UserName
            , SubmittedAt          = CONVERT(DATETIME, NULL)
            , DV.DivisionId
            , DS.DistrictId
            , PRO.ThanaId
            , UserId               = AU.UserId
            , AreaOfficeId         = COALESCE(AO_U.AreaOfficeId, AO_TH.AreaOfficeId)
            , RegionalOfficeId     = COALESCE(RO_U.RegionalOfficeId, AO_TH.RegionalOfficeId)
            , RegionalOfficeName   = COALESCE(RO_U.RegionalOfficeName, AO_TH.RegionalOfficeName)
            , DivisionalOfficeId   = COALESCE(DI_U.DivisionalOfficeId, AO_TH.DivisionalOfficeId)
            , DivisionalOfficeName = COALESCE(DI_U.DivisionalOfficeName, AO_TH.DivisionalOfficeName)
        FROM dbo.tbl_Provider_Master PRO WITH (NOLOCK)
        LEFT JOIN dbo.tbl_Geo_Thana TH WITH (NOLOCK)
            ON TH.ThanaId = PRO.ThanaId
        LEFT JOIN dbo.tbl_Geo_District DS WITH (NOLOCK)
            ON DS.DistrictId = TH.DistrictId
        LEFT JOIN dbo.tbl_Geo_Division DV WITH (NOLOCK)
            ON DV.DivisionId = DS.DivisionId
        OUTER APPLY
        (
            SELECT TOP 1
                  U.UserId
                , U.UserName
                , U.AreaOfficeId
            FROM dbo.tbl_UserWiseProviderAssignDetails UPAD WITH (NOLOCK)
            INNER JOIN dbo.tbl_UserWiseProviderAssignMaster UPAM WITH (NOLOCK)
                ON UPAM.UserWiseProviderAssignMasterId = UPAD.UserWiseProviderAssignMasterId
            INNER JOIN dbo.tbl_Auth_User U WITH (NOLOCK)
                ON U.UserId = UPAM.UserId
               AND ISNULL(U.IsActive, 0) = 1
            WHERE UPAD.ProviderId = PRO.ProviderId
              AND (@UserId IS NULL OR U.UserId = @UserId)
              AND (@ProgramId IS NULL OR ISNULL(UPAD.ProgramId, PRO.ProgramId) = @ProgramId)
            ORDER BY
                  CASE WHEN U.AreaOfficeId IS NOT NULL THEN 0 ELSE 1 END
                , CASE WHEN ISNULL(UPAD.ProgramId, PRO.ProgramId) = PRO.ProgramId THEN 0 ELSE 1 END
                , UPAM.UserWiseProviderAssignMasterId DESC
        ) AU
        LEFT JOIN dbo.tbl_Office_Area AO_U WITH (NOLOCK)
            ON AO_U.AreaOfficeId = AU.AreaOfficeId
        LEFT JOIN dbo.tbl_Office_Regional RO_U WITH (NOLOCK)
            ON RO_U.RegionalOfficeId = AO_U.RegionalOfficeId
        LEFT JOIN dbo.tbl_Office_Divisional DI_U WITH (NOLOCK)
            ON DI_U.DivisionalOfficeId = RO_U.DivisionalOfficeId
        OUTER APPLY
        (
            SELECT TOP 1
                  OAR.AreaOfficeId
                , OAR.AreaOfficeName
                , ORR.RegionalOfficeId
                , ORR.RegionalOfficeName
                , ODD.DivisionalOfficeId
                , ODD.DivisionalOfficeName
            FROM dbo.tbl_AreaOfficeWiseDistrictThanaDetail AOWDT WITH (NOLOCK)
            INNER JOIN dbo.tbl_AreaOfficeWiseDistrictThanaMaster AOWMT WITH (NOLOCK)
                ON AOWDT.AreaOfficeWiseDistrictThanaMasterId = AOWMT.AreaOfficeWiseDistrictThanaMasterId
            INNER JOIN dbo.tbl_Office_Area OAR WITH (NOLOCK)
                ON AOWMT.AreaOfficeId = OAR.AreaOfficeId
            LEFT JOIN dbo.tbl_Office_Regional ORR WITH (NOLOCK)
                ON OAR.RegionalOfficeId = ORR.RegionalOfficeId
            LEFT JOIN dbo.tbl_Office_Divisional ODD WITH (NOLOCK)
                ON ORR.DivisionalOfficeId = ODD.DivisionalOfficeId
            WHERE AOWDT.ThanaId = PRO.ThanaId
            ORDER BY AOWMT.AreaOfficeWiseDistrictThanaMasterId DESC
        ) AO_TH
        WHERE PRO.ApprovalStatus = 'Approved'
          AND PRO.IsActive = 1
          AND PRO.ProviderCode IS NOT NULL
          AND (@ProgramId IS NULL OR PRO.ProgramId = @ProgramId OR AU.UserId IS NOT NULL)
          AND (@UserId IS NULL OR AU.UserId = @UserId)
          AND (@ThanaId IS NULL OR PRO.ThanaId = @ThanaId)
          AND (@DistrictId IS NULL OR DS.DistrictId = @DistrictId)
          AND (@DivisionId IS NULL OR DV.DivisionId = @DivisionId)
          AND (@AreaOfficeId IS NULL OR COALESCE(AO_U.AreaOfficeId, AO_TH.AreaOfficeId) = @AreaOfficeId)
          AND (@RegionalOfficeId IS NULL OR COALESCE(RO_U.RegionalOfficeId, AO_TH.RegionalOfficeId) = @RegionalOfficeId)
          AND (@DivisionalOfficeId IS NULL OR COALESCE(DI_U.DivisionalOfficeId, AO_TH.DivisionalOfficeId) = @DivisionalOfficeId)
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.tbl_CheckList_Submission S WITH (NOLOCK)
              WHERE S.ProviderId = PRO.ProviderId
                AND ISNULL(S.IsDraft, 0) = 0
                AND (@ProgramId IS NULL OR S.ProgramId = @ProgramId)
                AND (@SetId IS NULL OR S.SetId = @SetId)
                AND (@UserId IS NULL OR S.UserId = @UserId)
                AND (@FromDate IS NULL OR S.SubmittedAt >= @FromDate)
                AND (@ToDate IS NULL OR S.SubmittedAt < DATEADD(DAY, 1, @ToDate))
          )
        ORDER BY PRO.ProviderName
        OPTION (RECOMPILE);

        RETURN;
    END

    SELECT
          CS.SubmissionId
        , CS.ProviderId
        , AO.AreaOfficeName
        , PRO.ProviderCode
        , PRO.ProviderName
        , DV.DivisionName AS Division
        , DS.DistrictName AS District
        , TH.ThanaName    AS Upazila
        , PRO.UnionName   AS UnionName
        , PRO.WardOrMarket
        , PRO.PresentAddress
        , PRO.Outlet
        , PRO.MobileNo
        , U.UserName
        , CS.SubmittedAt
        , DV.DivisionId
        , DS.DistrictId
        , PRO.ThanaId
        , CS.UserId
        , U.AreaOfficeId
        , RO.RegionalOfficeId
        , RO.RegionalOfficeName
        , DI.DivisionalOfficeId
        , DI.DivisionalOfficeName
    FROM dbo.tbl_CheckList_Submission CS WITH (NOLOCK)
    LEFT JOIN dbo.tbl_Provider_Master PRO WITH (NOLOCK)
        ON CS.ProviderId = PRO.ProviderId
    LEFT JOIN dbo.tbl_Geo_Thana TH WITH (NOLOCK)
        ON TH.ThanaId = PRO.ThanaId
    LEFT JOIN dbo.tbl_Geo_District DS WITH (NOLOCK)
        ON DS.DistrictId = TH.DistrictId
    LEFT JOIN dbo.tbl_Geo_Division DV WITH (NOLOCK)
        ON DV.DivisionId = DS.DivisionId
    LEFT JOIN dbo.tbl_Auth_User U WITH (NOLOCK)
        ON U.UserId = CS.UserId
    LEFT JOIN dbo.tbl_Office_Area AO WITH (NOLOCK)
        ON AO.AreaOfficeId = U.AreaOfficeId
    LEFT JOIN dbo.tbl_Office_Regional RO WITH (NOLOCK)
        ON RO.RegionalOfficeId = AO.RegionalOfficeId
    LEFT JOIN dbo.tbl_Office_Divisional DI WITH (NOLOCK)
        ON DI.DivisionalOfficeId = RO.DivisionalOfficeId
    WHERE PRO.IsActive = 1
      AND (@FromDate IS NULL OR CS.SubmittedAt >= @FromDate)
      AND (@ToDate IS NULL OR CS.SubmittedAt < DATEADD(DAY, 1, @ToDate))
      AND (@ProgramId IS NULL OR CS.ProgramId = @ProgramId)
      AND (@SetId IS NULL OR CS.SetId = @SetId)
      AND (@ThanaId IS NULL OR PRO.ThanaId = @ThanaId)
      AND (@DistrictId IS NULL OR DS.DistrictId = @DistrictId)
      AND (@DivisionId IS NULL OR DV.DivisionId = @DivisionId)
      AND (@AreaOfficeId IS NULL OR U.AreaOfficeId = @AreaOfficeId)
      AND (@RegionalOfficeId IS NULL OR AO.RegionalOfficeId = @RegionalOfficeId)
      AND (@DivisionalOfficeId IS NULL OR DI.DivisionalOfficeId = @DivisionalOfficeId)
      AND (@UserId IS NULL OR CS.UserId = @UserId)
    ORDER BY CS.SubmittedAt DESC
    OPTION (RECOMPILE);
END
GO
