USE [EPROGRAMDB_SMC]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ============================================================================
   1. Pink Star Training Status: Target vs Achievement
   ============================================================================ */
IF OBJECT_ID('dbo.sp_GET_PSPTrainingStatusTargetAchievement_Dashboard', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GET_PSPTrainingStatusTargetAchievement_Dashboard
GO

CREATE PROCEDURE dbo.sp_GET_PSPTrainingStatusTargetAchievement_Dashboard
    @FromDate DATETIME = NULL,
    @ToDate DATETIME = NULL,
    @AreaOfficeId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EffectiveFromDate DATE =
        CAST(ISNULL(@FromDate, DATEFROMPARTS(YEAR(GETDATE()), 1, 1)) AS DATE);
    DECLARE @EffectiveToDate DATE = CAST(ISNULL(@ToDate, GETDATE()) AS DATE);

    IF @EffectiveFromDate > @EffectiveToDate
    BEGIN
        DECLARE @SwapDate DATE = @EffectiveFromDate;
        SET @EffectiveFromDate = @EffectiveToDate;
        SET @EffectiveToDate = @SwapDate;
    END;

    ;WITH TrainingTypes AS
    (
        SELECT 'Basic' AS TrainingType, 1 AS SortOrder
        UNION ALL
        SELECT 'Refresher', 2
    ),
    TargetBase AS
    (
        SELECT
            TrainingType =
                CASE
                    WHEN UPPER(LTRIM(RTRIM(TTM.TrainingType))) = 'BASIC' THEN 'Basic'
                    WHEN UPPER(LTRIM(RTRIM(TTM.TrainingType))) = 'REFRESHER' THEN 'Refresher'
                END,
            AnnualTarget = SUM(CONVERT(DECIMAL(18, 4), TTD.TargetQty)),
            OverlapFromDate =
                CASE
                    WHEN CAST(FY.StartDate AS DATE) > @EffectiveFromDate
                        THEN CAST(FY.StartDate AS DATE)
                    ELSE @EffectiveFromDate
                END,
            OverlapToDate =
                CASE
                    WHEN CAST(FY.EndDate AS DATE) < @EffectiveToDate
                        THEN CAST(FY.EndDate AS DATE)
                    ELSE @EffectiveToDate
                END
        FROM dbo.tbl_TrainingTargetMaster TTM WITH (NOLOCK)
        INNER JOIN dbo.tbl_TrainingTargetDetail TTD WITH (NOLOCK)
            ON TTD.TrainingTargetMasterId = TTM.TrainingTargetMasterId
        INNER JOIN dbo.tblFinancialYear FY WITH (NOLOCK)
            ON FY.FinancialYearId = TTM.FinancialYearId
        WHERE TTM.ProgramId = 31
          AND UPPER(LTRIM(RTRIM(TTM.TrainingType))) IN ('BASIC', 'REFRESHER')
          AND (@AreaOfficeId IS NULL OR TTD.AreaOfficeId = @AreaOfficeId)
          AND CAST(FY.StartDate AS DATE) <= @EffectiveToDate
          AND CAST(FY.EndDate AS DATE) >= @EffectiveFromDate
        GROUP BY
            CASE
                WHEN UPPER(LTRIM(RTRIM(TTM.TrainingType))) = 'BASIC' THEN 'Basic'
                WHEN UPPER(LTRIM(RTRIM(TTM.TrainingType))) = 'REFRESHER' THEN 'Refresher'
            END,
            CASE
                WHEN CAST(FY.StartDate AS DATE) > @EffectiveFromDate
                    THEN CAST(FY.StartDate AS DATE)
                ELSE @EffectiveFromDate
            END,
            CASE
                WHEN CAST(FY.EndDate AS DATE) < @EffectiveToDate
                    THEN CAST(FY.EndDate AS DATE)
                ELSE @EffectiveToDate
            END
    ),
    Targets AS
    (
        SELECT
            TrainingType,
            TargetCount = CONVERT(INT, ROUND(SUM(
                (AnnualTarget / 12.0)
                * (DATEDIFF(MONTH, OverlapFromDate, OverlapToDate) + 1)
            ), 0))
        FROM TargetBase
        WHERE OverlapFromDate <= OverlapToDate
        GROUP BY TrainingType
    ),
    TrainingBase AS
    (
        SELECT DISTINCT
            TPD.ProviderId,
            OAR.AreaOfficeId,
            TrainingType =
                CASE
                    WHEN UPPER(LTRIM(RTRIM(TIM.TrainingType))) = 'BASIC' THEN 'Basic'
                    WHEN UPPER(LTRIM(RTRIM(TIM.TrainingType))) = 'REFRESHER' THEN 'Refresher'
                END,
            EffectiveTrainingDate = CAST(
                COALESCE(TIM.ToDate, TIM.FromDate, TIM.EntryDateTime) AS DATE
            ),
            ApprovalStatus = ISNULL(LTRIM(RTRIM(TPR.ApprovalStatus)), '')
        FROM dbo.tbl_TrainingInfoMaster TIM WITH (NOLOCK)
        INNER JOIN dbo.tbl_TrainingParticipant_Request TPR WITH (NOLOCK)
            ON TPR.TrainingInfoMasterId = TIM.TrainingInfoMasterId
        INNER JOIN dbo.tbl_TrainingParticipant_Detail TPD WITH (NOLOCK)
            ON TPD.TrainingParticipantRequestId = TPR.TrainingParticipantRequestId
        INNER JOIN dbo.tbl_Provider_Master PRO WITH (NOLOCK)
            ON PRO.ProviderId = TPD.ProviderId
        LEFT JOIN dbo.tbl_AreaOfficeWiseDistrictThanaDetail AOWDT WITH (NOLOCK)
            ON AOWDT.ThanaId = PRO.ThanaId
        LEFT JOIN dbo.tbl_AreaOfficeWiseDistrictThanaMaster AOWMT WITH (NOLOCK)
            ON AOWMT.AreaOfficeWiseDistrictThanaMasterId = AOWDT.AreaOfficeWiseDistrictThanaMasterId
        LEFT JOIN dbo.tbl_Office_Area OAR WITH (NOLOCK)
            ON OAR.AreaOfficeId = AOWMT.AreaOfficeId
        WHERE TIM.ProgramId = 31
          AND PRO.ProgramId = 31
          AND PRO.IsActive = 1
          AND LTRIM(RTRIM(ISNULL(PRO.ApprovalStatus, ''))) = 'Approved'
          AND NULLIF(LTRIM(RTRIM(PRO.ProviderCode)), '') IS NOT NULL
          AND TPD.ProviderId IS NOT NULL
          AND UPPER(LTRIM(RTRIM(TIM.TrainingType))) IN ('BASIC', 'REFRESHER')
          AND (@AreaOfficeId IS NULL OR OAR.AreaOfficeId = @AreaOfficeId)
    ),
    Achievements AS
    (
        SELECT
            TrainingType,
            AchievementCount = COUNT(DISTINCT ProviderId)
        FROM TrainingBase
        WHERE EffectiveTrainingDate >= @EffectiveFromDate
          AND EffectiveTrainingDate < DATEADD(DAY, 1, @EffectiveToDate)
          AND ApprovalStatus = 'Approved'
        GROUP BY TrainingType
    )
    SELECT
        Label = TT.TrainingType,
        TargetCount = ISNULL(T.TargetCount, 0),
        AchievementCount = ISNULL(A.AchievementCount, 0)
    FROM TrainingTypes TT
    LEFT JOIN Targets T
        ON T.TrainingType = TT.TrainingType
    LEFT JOIN Achievements A
        ON A.TrainingType = TT.TrainingType
    ORDER BY TT.SortOrder;
END
GO

/* ============================================================================
   2. Trained Pink Star Provider (Area office wise) - Unified with Training Module
   ============================================================================ */
IF OBJECT_ID('dbo.sp_GET_PSPTrainedProviderByAreaOffice_Dashboard', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GET_PSPTrainedProviderByAreaOffice_Dashboard
GO

CREATE PROCEDURE dbo.sp_GET_PSPTrainedProviderByAreaOffice_Dashboard
    @FromDate DATETIME = NULL,
    @ToDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EffectiveFromDate DATE =
        CAST(ISNULL(@FromDate, DATEFROMPARTS(YEAR(GETDATE()), 1, 1)) AS DATE);
    DECLARE @EffectiveToDate DATE = CAST(ISNULL(@ToDate, GETDATE()) AS DATE);

    IF @EffectiveFromDate > @EffectiveToDate
    BEGIN
        DECLARE @SwapDate DATE = @EffectiveFromDate;
        SET @EffectiveFromDate = @EffectiveToDate;
        SET @EffectiveToDate = @SwapDate;
    END;

    ;WITH TrainingCountByArea AS
    (
        SELECT
            OAR.AreaOfficeId,
            TrainingCount = COUNT(DISTINCT TPD.ProviderId)
        FROM dbo.tbl_TrainingInfoMaster TIM WITH (NOLOCK)
        INNER JOIN dbo.tbl_TrainingParticipant_Request TPR WITH (NOLOCK)
            ON TPR.TrainingInfoMasterId = TIM.TrainingInfoMasterId
        INNER JOIN dbo.tbl_TrainingParticipant_Detail TPD WITH (NOLOCK)
            ON TPD.TrainingParticipantRequestId = TPR.TrainingParticipantRequestId
        INNER JOIN dbo.tbl_Provider_Master PRO WITH (NOLOCK)
            ON PRO.ProviderId = TPD.ProviderId
        INNER JOIN dbo.tbl_AreaOfficeWiseDistrictThanaDetail AOWDT WITH (NOLOCK)
            ON AOWDT.ThanaId = PRO.ThanaId
        INNER JOIN dbo.tbl_AreaOfficeWiseDistrictThanaMaster AOWMT WITH (NOLOCK)
            ON AOWMT.AreaOfficeWiseDistrictThanaMasterId = AOWDT.AreaOfficeWiseDistrictThanaMasterId
        INNER JOIN dbo.tbl_Office_Area OAR WITH (NOLOCK)
            ON OAR.AreaOfficeId = AOWMT.AreaOfficeId
        WHERE TIM.ProgramId = 31
          AND PRO.ProgramId = 31
          AND PRO.IsActive = 1
          AND LTRIM(RTRIM(ISNULL(PRO.ApprovalStatus, ''))) = 'Approved'
          AND NULLIF(LTRIM(RTRIM(PRO.ProviderCode)), '') IS NOT NULL
          AND TPD.ProviderId IS NOT NULL
          AND UPPER(LTRIM(RTRIM(TIM.TrainingType))) = 'BASIC'
          AND ISNULL(LTRIM(RTRIM(TPR.ApprovalStatus)), '') = 'Approved'
          AND CAST(COALESCE(TIM.ToDate, TIM.FromDate, TIM.EntryDateTime) AS DATE) >= @EffectiveFromDate
          AND CAST(COALESCE(TIM.ToDate, TIM.FromDate, TIM.EntryDateTime) AS DATE) < DATEADD(DAY, 1, @EffectiveToDate)
        GROUP BY OAR.AreaOfficeId
    )
    SELECT
        OA.AreaOfficeName,
        TrainingCount = ISNULL(TA.TrainingCount, 0)
    FROM dbo.tbl_Office_Area OA WITH (NOLOCK)
    LEFT JOIN TrainingCountByArea TA
        ON TA.AreaOfficeId = OA.AreaOfficeId
    WHERE ISNULL(LTRIM(RTRIM(OA.AreaOfficeName)), '') <> ''
    ORDER BY
        ISNULL(TA.TrainingCount, 0) DESC,
        OA.AreaOfficeName ASC;
END
GO
