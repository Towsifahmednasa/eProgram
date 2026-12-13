USE [EPROGRAMDB_SMC]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.tbl_CheckList_Submission')
      AND name = 'IX_tbl_CheckList_Submission_VisitReport'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_CheckList_Submission_VisitReport
    ON dbo.tbl_CheckList_Submission (IsDraft, SubmittedAt DESC, SubmissionId DESC)
    INCLUDE (ProviderId, ProgramId, SetId, UserId, CreatedAt);
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.tbl_CheckList_Submission')
      AND name = 'IX_tbl_CheckList_Submission_UniqueVisit'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_CheckList_Submission_UniqueVisit
    ON dbo.tbl_CheckList_Submission (IsDraft, ProviderId, SubmittedAt DESC, SubmissionId DESC)
    INCLUDE (ProgramId, SetId, UserId, CreatedAt);
END
GO

IF OBJECT_ID('dbo.sp_ProviderVisitReport_GetList', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_ProviderVisitReport_GetList
GO

CREATE PROCEDURE dbo.sp_ProviderVisitReport_GetList
(
      @FromDate            DATE          = NULL
    , @ToDate              DATE          = NULL
    , @VisitType           VARCHAR(20)   = 'AllVisit' -- 'AllVisit' or 'UniqueVisit'
    , @ProgramId           INT           = NULL
    , @SetId               INT           = NULL
    , @DivisionalOfficeId  INT           = NULL
    , @RegionalOfficeId    INT           = NULL
    , @AreaOfficeId        INT           = NULL
    , @DivisionId          INT           = NULL
    , @DistrictId          INT           = NULL
    , @ThanaId             INT           = NULL
    , @UserId              INT           = NULL
    , @SearchText          NVARCHAR(200) = NULL
    , @LoginUserId         INT           = NULL
    , @PageNo              INT           = 1
    , @PageSize            INT           = 10
    , @IsExport            BIT           = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsSuperAdmin BIT = 0;
    DECLARE @AreaOfficeIds NVARCHAR(MAX) = NULL;

    IF @LoginUserId IS NOT NULL
    BEGIN
        SELECT 
              @IsSuperAdmin = ISNULL(U.IsSuperAdmin, 0)
            , @AreaOfficeIds = U.AreaOfficeIds
        FROM dbo.tbl_Auth_User U WITH (NOLOCK)
        WHERE U.UserId = @LoginUserId;
    END

    IF @PageNo IS NULL OR @PageNo <= 0 SET @PageNo = 1;
    IF @SearchText IS NOT NULL AND LTRIM(RTRIM(@SearchText)) = '' SET @SearchText = NULL;

    DECLARE @HasGeoOrSearchOrAccessFilter BIT = 0;
    IF @ThanaId IS NOT NULL
       OR @DistrictId IS NOT NULL
       OR @DivisionId IS NOT NULL
       OR @AreaOfficeId IS NOT NULL
       OR @RegionalOfficeId IS NOT NULL
       OR @DivisionalOfficeId IS NOT NULL
       OR @SearchText IS NOT NULL
       OR (@LoginUserId IS NOT NULL AND @IsSuperAdmin = 0)
    BEGIN
        SET @HasGeoOrSearchOrAccessFilter = 1;
    END

    DECLARE @TotalCount INT = 0;

    CREATE TABLE #PagedSubmissions (
        SL INT,
        SubmissionId INT PRIMARY KEY
    );

    -- Fast path: AllVisit with no geo/office/search/user-restriction filters
    IF @VisitType <> 'UniqueVisit' AND @HasGeoOrSearchOrAccessFilter = 0
    BEGIN
        SELECT @TotalCount = COUNT(*)
        FROM dbo.tbl_CheckList_Submission CS WITH (NOLOCK)
        WHERE CS.IsDraft = 0
          AND (@FromDate IS NULL OR CS.SubmittedAt >= @FromDate)
          AND (@ToDate IS NULL OR CS.SubmittedAt < DATEADD(DAY, 1, @ToDate))
          AND (@ProgramId IS NULL OR CS.ProgramId = @ProgramId)
          AND (@SetId IS NULL OR CS.SetId = @SetId)
          AND (@UserId IS NULL OR CS.UserId = @UserId)
        OPTION (MAXDOP 1, RECOMPILE);

        IF @TotalCount = 0
        BEGIN
            SELECT 
                TotalCount = 0, SL = 0, SubmissionId = 0, VisitedDate = '',
                ProviderCode = '', ProviderName = '', ProgramName = '', SetName = '',
                UserName = '', Mobile = '', Address = '', DivisionName = '', DistrictName = ''
            WHERE 1 = 0;

            SELECT
                SubmissionId = 0, QuestionTitle = CAST('' AS NVARCHAR(MAX)),
                SortOrd = 0, AnswerVal = CAST('' AS NVARCHAR(MAX))
            WHERE 1 = 0;
            RETURN;
        END

        IF @IsExport = 1 OR @PageSize <= 0
        BEGIN
            INSERT INTO #PagedSubmissions (SL, SubmissionId)
            SELECT 
                ROW_NUMBER() OVER (ORDER BY CS.SubmittedAt DESC, CS.SubmissionId DESC),
                CS.SubmissionId
            FROM dbo.tbl_CheckList_Submission CS WITH (NOLOCK)
            WHERE CS.IsDraft = 0
              AND (@FromDate IS NULL OR CS.SubmittedAt >= @FromDate)
              AND (@ToDate IS NULL OR CS.SubmittedAt < DATEADD(DAY, 1, @ToDate))
              AND (@ProgramId IS NULL OR CS.ProgramId = @ProgramId)
              AND (@SetId IS NULL OR CS.SetId = @SetId)
              AND (@UserId IS NULL OR CS.UserId = @UserId)
            ORDER BY CS.SubmittedAt DESC, CS.SubmissionId DESC
            OPTION (MAXDOP 1, RECOMPILE);
        END
        ELSE
        BEGIN
            INSERT INTO #PagedSubmissions (SL, SubmissionId)
            SELECT 
                ROW_NUMBER() OVER (ORDER BY CS.SubmittedAt DESC, CS.SubmissionId DESC),
                CS.SubmissionId
            FROM dbo.tbl_CheckList_Submission CS WITH (NOLOCK)
            WHERE CS.IsDraft = 0
              AND (@FromDate IS NULL OR CS.SubmittedAt >= @FromDate)
              AND (@ToDate IS NULL OR CS.SubmittedAt < DATEADD(DAY, 1, @ToDate))
              AND (@ProgramId IS NULL OR CS.ProgramId = @ProgramId)
              AND (@SetId IS NULL OR CS.SetId = @SetId)
              AND (@UserId IS NULL OR CS.UserId = @UserId)
            ORDER BY CS.SubmittedAt DESC, CS.SubmissionId DESC
            OFFSET ((@PageNo - 1) * @PageSize) ROWS
            FETCH NEXT @PageSize ROWS ONLY
            OPTION (MAXDOP 1, RECOMPILE);
        END
    END
    ELSE
    BEGIN
        -- Filtered / UniqueVisit path (heap temp table, no PK sort overhead)
        CREATE TABLE #FilteredSubmissions (
            SubmissionId INT,
            ProviderId   INT,
            SubmittedAt  DATETIME2
        );

        IF @VisitType = 'UniqueVisit' AND @HasGeoOrSearchOrAccessFilter = 0
        BEGIN
            ;WITH FilteredRanked AS (
                SELECT 
                    CS.SubmissionId,
                    CS.ProviderId,
                    CS.SubmittedAt AS EffectiveSubmittedAt,
                    ROW_NUMBER() OVER (
                        PARTITION BY CS.ProviderId 
                        ORDER BY CS.SubmittedAt DESC, CS.SubmissionId DESC
                    ) AS ProviderRank
                FROM dbo.tbl_CheckList_Submission CS WITH (NOLOCK)
                WHERE CS.IsDraft = 0
                  AND (@FromDate IS NULL OR CS.SubmittedAt >= @FromDate)
                  AND (@ToDate IS NULL OR CS.SubmittedAt < DATEADD(DAY, 1, @ToDate))
                  AND (@ProgramId IS NULL OR CS.ProgramId = @ProgramId)
                  AND (@SetId IS NULL OR CS.SetId = @SetId)
                  AND (@UserId IS NULL OR CS.UserId = @UserId)
            )
            INSERT INTO #FilteredSubmissions (SubmissionId, ProviderId, SubmittedAt)
            SELECT SubmissionId, ProviderId, EffectiveSubmittedAt
            FROM FilteredRanked
            WHERE ProviderRank = 1
            OPTION (MAXDOP 1, RECOMPILE);
        END
        ELSE IF @VisitType = 'UniqueVisit'
        BEGIN
            ;WITH FilteredRanked AS (
                SELECT 
                    CS.SubmissionId,
                    CS.ProviderId,
                    ISNULL(CS.SubmittedAt, CS.CreatedAt) AS EffectiveSubmittedAt,
                    ROW_NUMBER() OVER (
                        PARTITION BY CS.ProviderId 
                        ORDER BY ISNULL(CS.SubmittedAt, CS.CreatedAt) DESC, CS.SubmissionId DESC
                    ) AS ProviderRank
                FROM dbo.tbl_CheckList_Submission CS WITH (NOLOCK)
                JOIN dbo.tbl_Provider_Master PRO WITH (NOLOCK) ON CS.ProviderId = PRO.ProviderId
                LEFT JOIN dbo.tbl_Auth_User U WITH (NOLOCK) ON CS.UserId = U.UserId
                LEFT JOIN dbo.tbl_Geo_Thana TH WITH (NOLOCK) ON PRO.ThanaId = TH.ThanaId
                LEFT JOIN dbo.tbl_Geo_District DS WITH (NOLOCK) ON TH.DistrictId = DS.DistrictId
                LEFT JOIN dbo.tbl_Geo_Division DV WITH (NOLOCK) ON DS.DivisionId = DV.DivisionId
                LEFT JOIN dbo.tbl_Office_Area AO WITH (NOLOCK) ON U.AreaOfficeId = AO.AreaOfficeId
                LEFT JOIN dbo.tbl_Office_Regional RO WITH (NOLOCK) ON AO.RegionalOfficeId = RO.RegionalOfficeId
                LEFT JOIN dbo.tbl_Office_Divisional DI WITH (NOLOCK) ON RO.DivisionalOfficeId = DI.DivisionalOfficeId
                WHERE CS.IsDraft = 0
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
                  AND (@SearchText IS NULL 
                       OR PRO.ProviderName LIKE '%' + @SearchText + '%' 
                       OR PRO.ProviderCode LIKE '%' + @SearchText + '%' 
                       OR PRO.MobileNo LIKE '%' + @SearchText + '%' 
                       OR PRO.PresentAddress LIKE '%' + @SearchText + '%' 
                       OR U.UserName LIKE '%' + @SearchText + '%'
                       OR CS.SetName LIKE '%' + @SearchText + '%')
                  AND (
                        @LoginUserId IS NULL
                        OR @IsSuperAdmin = 1
                        OR (
                            EXISTS
                            (
                                SELECT 1
                                FROM dbo.tbl_User_ProgrameDetail PD WITH (NOLOCK)
                                WHERE PD.ProgramId = CS.ProgramId
                                  AND PD.UserId = @LoginUserId
                                  AND ISNULL(PD.IsActive, 1) = 1
                            )
                            AND (
                                @AreaOfficeIds IS NULL
                                OR LTRIM(RTRIM(@AreaOfficeIds)) = ''
                                OR U.AreaOfficeId IN (
                                    SELECT TRY_CONVERT(INT, LTRIM(RTRIM(value)))
                                    FROM STRING_SPLIT(@AreaOfficeIds, ',')
                                    WHERE TRY_CONVERT(INT, LTRIM(RTRIM(value))) IS NOT NULL
                                )
                            )
                        )
                  )
            )
            INSERT INTO #FilteredSubmissions (SubmissionId, ProviderId, SubmittedAt)
            SELECT SubmissionId, ProviderId, EffectiveSubmittedAt
            FROM FilteredRanked
            WHERE ProviderRank = 1
            OPTION (MAXDOP 1, RECOMPILE);
        END
        ELSE
        BEGIN
            INSERT INTO #FilteredSubmissions (SubmissionId, ProviderId, SubmittedAt)
            SELECT 
                CS.SubmissionId,
                CS.ProviderId,
                ISNULL(CS.SubmittedAt, CS.CreatedAt)
            FROM dbo.tbl_CheckList_Submission CS WITH (NOLOCK)
            JOIN dbo.tbl_Provider_Master PRO WITH (NOLOCK) ON CS.ProviderId = PRO.ProviderId
            LEFT JOIN dbo.tbl_Auth_User U WITH (NOLOCK) ON CS.UserId = U.UserId
            LEFT JOIN dbo.tbl_Geo_Thana TH WITH (NOLOCK) ON PRO.ThanaId = TH.ThanaId
            LEFT JOIN dbo.tbl_Geo_District DS WITH (NOLOCK) ON TH.DistrictId = DS.DistrictId
            LEFT JOIN dbo.tbl_Geo_Division DV WITH (NOLOCK) ON DS.DivisionId = DV.DivisionId
            LEFT JOIN dbo.tbl_Office_Area AO WITH (NOLOCK) ON U.AreaOfficeId = AO.AreaOfficeId
            LEFT JOIN dbo.tbl_Office_Regional RO WITH (NOLOCK) ON AO.RegionalOfficeId = RO.RegionalOfficeId
            LEFT JOIN dbo.tbl_Office_Divisional DI WITH (NOLOCK) ON RO.DivisionalOfficeId = DI.DivisionalOfficeId
            WHERE CS.IsDraft = 0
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
              AND (@SearchText IS NULL 
                   OR PRO.ProviderName LIKE '%' + @SearchText + '%' 
                   OR PRO.ProviderCode LIKE '%' + @SearchText + '%' 
                   OR PRO.MobileNo LIKE '%' + @SearchText + '%' 
                   OR PRO.PresentAddress LIKE '%' + @SearchText + '%' 
                   OR U.UserName LIKE '%' + @SearchText + '%'
                   OR CS.SetName LIKE '%' + @SearchText + '%')
              AND (
                    @LoginUserId IS NULL
                    OR @IsSuperAdmin = 1
                    OR (
                        EXISTS
                        (
                            SELECT 1
                            FROM dbo.tbl_User_ProgrameDetail PD WITH (NOLOCK)
                            WHERE PD.ProgramId = CS.ProgramId
                              AND PD.UserId = @LoginUserId
                              AND ISNULL(PD.IsActive, 1) = 1
                        )
                        AND (
                            @AreaOfficeIds IS NULL
                            OR LTRIM(RTRIM(@AreaOfficeIds)) = ''
                            OR U.AreaOfficeId IN (
                                SELECT TRY_CONVERT(INT, LTRIM(RTRIM(value)))
                                FROM STRING_SPLIT(@AreaOfficeIds, ',')
                                WHERE TRY_CONVERT(INT, LTRIM(RTRIM(value))) IS NOT NULL
                            )
                        )
                    )
              )
            OPTION (MAXDOP 1, RECOMPILE);
        END

        SELECT @TotalCount = COUNT(*) FROM #FilteredSubmissions;

        IF @TotalCount = 0
        BEGIN
            SELECT 
                TotalCount = 0, SL = 0, SubmissionId = 0, VisitedDate = '',
                ProviderCode = '', ProviderName = '', ProgramName = '', SetName = '',
                UserName = '', Mobile = '', Address = '', DivisionName = '', DistrictName = ''
            WHERE 1 = 0;

            SELECT
                SubmissionId = 0, QuestionTitle = CAST('' AS NVARCHAR(MAX)),
                SortOrd = 0, AnswerVal = CAST('' AS NVARCHAR(MAX))
            WHERE 1 = 0;
            RETURN;
        END

        IF @IsExport = 1 OR @PageSize <= 0
        BEGIN
            INSERT INTO #PagedSubmissions (SL, SubmissionId)
            SELECT 
                ROW_NUMBER() OVER (ORDER BY SubmittedAt DESC, SubmissionId DESC),
                SubmissionId
            FROM #FilteredSubmissions
            ORDER BY SubmittedAt DESC, SubmissionId DESC
            OPTION (MAXDOP 1);
        END
        ELSE
        BEGIN
            INSERT INTO #PagedSubmissions (SL, SubmissionId)
            SELECT 
                ROW_NUMBER() OVER (ORDER BY SubmittedAt DESC, SubmissionId DESC),
                SubmissionId
            FROM #FilteredSubmissions
            ORDER BY SubmittedAt DESC, SubmissionId DESC
            OFFSET ((@PageNo - 1) * @PageSize) ROWS
            FETCH NEXT @PageSize ROWS ONLY
            OPTION (MAXDOP 1);
        END
    END

    -- Result Set 1: Paged Submission Metadata (no heavy SQL PIVOT)
    SELECT
        TotalCount = @TotalCount,
        PS.SL,
        CS.SubmissionId,
        VisitedDate = CONVERT(VARCHAR(11), CS.SubmittedAt, 106),
        ProviderCode = PRO.ProviderCode,
        ProviderName = PRO.ProviderName,
        ProgramName = PRG.ProgramName,
        SetName = ISNULL(NULLIF(CS.SetName, ''), CSET.SetName),
        UserName = U.UserName,
        Mobile = PRO.MobileNo,
        Address = ISNULL(NULLIF(PRO.PresentAddress, ''), CS.Address),
        DivisionName = DV.DivisionName,
        DistrictName = DS.DistrictName
    FROM #PagedSubmissions PS
    INNER JOIN dbo.tbl_CheckList_Submission CS WITH (NOLOCK) ON CS.SubmissionId = PS.SubmissionId
    INNER JOIN dbo.tbl_Provider_Master PRO WITH (NOLOCK) ON CS.ProviderId = PRO.ProviderId
    INNER JOIN dbo.tbl_PM_Program PRG WITH (NOLOCK) ON CS.ProgramId = PRG.ProgramId
    LEFT JOIN dbo.tbl_CheckList_Set CSET WITH (NOLOCK) ON CS.SetId = CSET.SetId
    LEFT JOIN dbo.tbl_Auth_User U WITH (NOLOCK) ON CS.UserId = U.UserId
    LEFT JOIN dbo.tbl_Geo_Thana TH WITH (NOLOCK) ON PRO.ThanaId = TH.ThanaId
    LEFT JOIN dbo.tbl_Geo_District DS WITH (NOLOCK) ON TH.DistrictId = DS.DistrictId
    LEFT JOIN dbo.tbl_Geo_Division DV WITH (NOLOCK) ON DS.DivisionId = DV.DivisionId
    ORDER BY PS.SL
    OPTION (MAXDOP 1);

    -- Result Set 2: Question Answers for Paged Submissions (pivoted in C# in < 2ms, avoids RESOURCE_SEMAPHORE)
    SELECT
        CA.SubmissionId,
        QuestionTitle = LTRIM(RTRIM(CBQ.QuestionTitle)),
        SortOrd = ISNULL(SQ.SortOrder, 999999),
        AnswerVal = COALESCE(
            NULLIF(LTRIM(RTRIM(CA.AnswerText)), ''),
            CASE 
                WHEN ISJSON(CA.OptionTextsJson) = 1 THEN 
                    (SELECT STRING_AGG(OptionText, ', ') FROM OPENJSON(CA.OptionTextsJson) WITH (OptionText NVARCHAR(MAX) '$.OptionText'))
                ELSE NULL 
            END,
            CA.SelectedOptionIdsJson
        )
    FROM #PagedSubmissions PS
    INNER JOIN dbo.tbl_CheckList_Submission CS WITH (NOLOCK) ON CS.SubmissionId = PS.SubmissionId
    INNER JOIN dbo.tbl_CheckList_Answer CA WITH (NOLOCK) ON CS.SubmissionId = CA.SubmissionId
    INNER JOIN dbo.tbl_CheckList_QuestionBank CBQ WITH (NOLOCK) ON CA.QuestionId = CBQ.QuestionId
    LEFT JOIN dbo.tbl_CheckList_SetQuestion SQ WITH (NOLOCK) ON SQ.SetId = CS.SetId AND SQ.QuestionId = CA.QuestionId AND SQ.IsActive = 1
    WHERE NULLIF(LTRIM(RTRIM(CBQ.QuestionTitle)), '') IS NOT NULL

    UNION ALL

    SELECT
        SubmissionId = CAST(NULL AS INT),
        QuestionTitle = LTRIM(RTRIM(CBQ.QuestionTitle)),
        SortOrd = ISNULL(SQ.SortOrder, 999999),
        AnswerVal = CAST(NULL AS NVARCHAR(MAX))
    FROM dbo.tbl_CheckList_SetQuestion SQ WITH (NOLOCK)
    INNER JOIN dbo.tbl_CheckList_QuestionBank CBQ WITH (NOLOCK) ON CBQ.QuestionId = SQ.QuestionId
    WHERE @SetId IS NOT NULL
      AND SQ.SetId = @SetId
      AND SQ.IsActive = 1
      AND NULLIF(LTRIM(RTRIM(CBQ.QuestionTitle)), '') IS NOT NULL
    ORDER BY SortOrd, QuestionTitle
    OPTION (MAXDOP 1, RECOMPILE);
END
GO
