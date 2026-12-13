USE [EPROGRAMDB_SMC]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('dbo.sp_GET_SalesStatusImplantTargetAchievementAreaOfficeWisePinkStar_Dash', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GET_SalesStatusImplantTargetAchievementAreaOfficeWisePinkStar_Dash
GO

CREATE PROCEDURE dbo.sp_GET_SalesStatusImplantTargetAchievementAreaOfficeWisePinkStar_Dash
    @AreaOfficeId INT = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NOT NULL AND @ToDate IS NOT NULL AND @FromDate > @ToDate
    BEGIN
        DECLARE @SwapDate DATE = @FromDate;
        SET @FromDate = @ToDate;
        SET @ToDate = @SwapDate;
    END;

    ;WITH TargetBase AS
    (
        SELECT
            OA.AreaOfficeId,
            AnnualTarget = SUM(CONVERT(DECIMAL(18, 4), ISNULL(D.TargetQty, 0))),
            OverlapMonths =
                CASE
                    WHEN @FromDate IS NULL OR @ToDate IS NULL THEN 12
                    ELSE
                        DATEDIFF(
                            MONTH,
                            CASE WHEN CAST(FY.StartDate AS DATE) > @FromDate THEN CAST(FY.StartDate AS DATE) ELSE @FromDate END,
                            CASE WHEN CAST(FY.EndDate AS DATE) < @ToDate THEN CAST(FY.EndDate AS DATE) ELSE @ToDate END
                        ) + 1
                END
        FROM dbo.tbl_ProjectionTargetMaster M WITH (NOLOCK)
        INNER JOIN dbo.tbl_ProjectionTargetDetail D WITH (NOLOCK)
            ON M.ProjectionTargetMasterId = D.ProjectionTargetMasterId
        LEFT JOIN dbo.tblFinancialYear FY WITH (NOLOCK)
            ON M.FinancialYearId = FY.FinancialYearId
        INNER JOIN dbo.tbl_Office_Area OA WITH (NOLOCK)
            ON M.AreaOfficeId = OA.AreaOfficeId
        WHERE OA.IsActive = 1
          AND (@AreaOfficeId IS NULL OR OA.AreaOfficeId = @AreaOfficeId)
          AND (D.ProductCode = '142005' OR D.ProductName = 'Implant')
          AND (@FromDate IS NULL OR CAST(FY.EndDate AS DATE) >= @FromDate)
          AND (@ToDate IS NULL OR CAST(FY.StartDate AS DATE) <= @ToDate)
        GROUP BY
            OA.AreaOfficeId,
            FY.FinancialYearId,
            FY.StartDate,
            FY.EndDate
    ),
    TargetData AS
    (
        SELECT
            AreaOfficeId,
            TargetQty = SUM(
                CASE
                    WHEN OverlapMonths > 0 THEN AnnualTarget * OverlapMonths / 12.0
                    ELSE 0
                END
            )
        FROM TargetBase
        GROUP BY AreaOfficeId
    ),
    ActualData AS
    (
        SELECT
            OA.AreaOfficeId,
            ActualQty = SUM(ISNULL(S.Qty, 0) * ISNULL(pro.convertion, 1))
        FROM [EProgramIntegration_DB].[dbo].[tbleSalesSalesInfo] S WITH (NOLOCK)
        LEFT JOIN [EProgramIntegration_DB].[dbo].[tbl_eSales_ProductMaterialInfoIntrigration] pro WITH (NOLOCK)
            ON S.ProductCode = pro.ProductCode
        INNER JOIN dbo.tbl_Office_Area OA WITH (NOLOCK)
            ON OA.IsActive = 1
           AND (
                S.Office = OA.AreaOfficeName
                OR S.Office LIKE OA.AreaOfficeName + '%'
                OR (OA.AreaOfficeName = 'Barishal' AND S.Office LIKE 'Barisal%')
                OR S.OfficeCode = OA.ArenaSystemCode
           )
        WHERE (@FromDate IS NULL OR S.MemoDate >= @FromDate)
          AND (@ToDate IS NULL OR S.MemoDate < DATEADD(DAY, 1, @ToDate))
          AND (@AreaOfficeId IS NULL OR OA.AreaOfficeId = @AreaOfficeId)
          AND (S.Product = 'Implant' OR S.ProductCode = '142005')
        GROUP BY OA.AreaOfficeId
    )
    SELECT
        OA.AreaOfficeId,
        OA.AreaOfficeName,
        '142005' AS ProductCode,
        'Implant' AS ProductName,
        CAST(ISNULL(T.TargetQty, 0) AS DECIMAL(18, 2)) AS TargetAmount,
        CAST(ISNULL(A.ActualQty, 0) AS DECIMAL(18, 2)) AS AchievementAmount
    FROM dbo.tbl_Office_Area OA WITH (NOLOCK)
    LEFT JOIN TargetData T
        ON OA.AreaOfficeId = T.AreaOfficeId
    LEFT JOIN ActualData A
        ON OA.AreaOfficeId = A.AreaOfficeId
    WHERE OA.IsActive = 1
      AND (@AreaOfficeId IS NULL OR OA.AreaOfficeId = @AreaOfficeId)
    ORDER BY OA.AreaOfficeName;
END
GO
