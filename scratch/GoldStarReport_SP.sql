USE [EPROGRAMDB_SMC];
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_GoldStarReport_GetFilters]
AS
BEGIN
    SET NOCOUNT ON;

    -- Single-pass distinct snapshot across tbleSalesSalesInfo for fast dropdown loading
    SELECT DISTINCT
          NULLIF(LTRIM(RTRIM(Office)), N'')           AS Office
        , NULLIF(LTRIM(RTRIM(division)), N'')         AS Division
        , NULLIF(LTRIM(RTRIM(district)), N'')         AS District
        , NULLIF(LTRIM(RTRIM(thana)), N'')            AS Thana
        , NULLIF(LTRIM(RTRIM(Product)), N'')          AS Product
        , NULLIF(LTRIM(RTRIM(ProductCode)), N'')      AS ProductCode
        , NULLIF(LTRIM(RTRIM(ProviderType)), N'')     AS ProviderType
        , NULLIF(LTRIM(RTRIM(ProgramOfficerID)), N'') AS ProgramOfficerID
        , NULLIF(LTRIM(RTRIM(ProgramOfficer)), N'')   AS ProgramOfficer
    INTO #FilterSrc
    FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo WITH (NOLOCK);

    -- Table 0: Offices
    SELECT DISTINCT Office
    FROM #FilterSrc
    WHERE Office IS NOT NULL
    ORDER BY Office;

    -- Table 1: Divisions
    SELECT DISTINCT Division
    FROM #FilterSrc
    WHERE Division IS NOT NULL
    ORDER BY Division;

    -- Table 2: Districts
    SELECT DISTINCT
          ISNULL(Division, N'') AS Division
        , District
    FROM #FilterSrc
    WHERE District IS NOT NULL
    ORDER BY District, Division;

    -- Table 3: Thanas
    SELECT DISTINCT
          ISNULL(Division, N'') AS Division
        , ISNULL(District, N'') AS District
        , Thana
    FROM #FilterSrc
    WHERE Thana IS NOT NULL
    ORDER BY Thana, District;

    -- Table 4: Products
    SELECT
          Product
        , MAX(ProductCode) AS ProductCode
    FROM #FilterSrc
    WHERE Product IS NOT NULL
    GROUP BY Product
    ORDER BY Product;

    -- Table 5: Programs (ProviderType mapped to tbl_PM_Program)
    SELECT DISTINCT
          F.ProviderType AS Value
        , COALESCE(NULLIF(LTRIM(RTRIM(P.ProgramName)), N''), F.ProviderType) AS Text
    FROM #FilterSrc F
    LEFT JOIN dbo.tbl_PM_Program P WITH (NOLOCK)
        ON P.IsActive = 1
       AND (
             LTRIM(RTRIM(P.ProgramShortName)) = F.ProviderType
             OR LTRIM(RTRIM(P.ProgramName)) = F.ProviderType
           )
    WHERE F.ProviderType IS NOT NULL
    ORDER BY Text ASC;

    -- Table 6: Program Officers
    SELECT
          F.ProgramOfficerID AS Value
        , MAX(F.ProgramOfficer) AS Text
    FROM #FilterSrc F
    WHERE F.ProgramOfficerID IS NOT NULL
      AND F.ProgramOfficer IS NOT NULL
    GROUP BY F.ProgramOfficerID
    ORDER BY Text ASC;

    DROP TABLE #FilterSrc;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_GoldStarReport_GetList]
(
      @FromDate         DATE          = NULL
    , @ToDate           DATE          = NULL
    , @Division         NVARCHAR(200) = NULL
    , @District         NVARCHAR(200) = NULL
    , @Thana            NVARCHAR(200) = NULL
    , @Office           NVARCHAR(200) = NULL
    , @ProgramName      NVARCHAR(200) = NULL
    , @ProgramOfficerId NVARCHAR(100) = NULL
    , @ProductList      NVARCHAR(MAX) = NULL
    , @SalesType        NVARCHAR(20)  = N'All'
    , @ReportType       NVARCHAR(20)  = N'Summary'
    , @SearchText       NVARCHAR(200) = NULL
    , @PageNumber       INT           = 1
    , @PageSize         INT           = 10
    , @IsExport         BIT           = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize IS NULL OR @PageSize < 1 SET @PageSize = 10;

    SET @Division         = NULLIF(LTRIM(RTRIM(@Division)), N'');
    SET @District         = NULLIF(LTRIM(RTRIM(@District)), N'');
    SET @Thana            = NULLIF(LTRIM(RTRIM(@Thana)), N'');
    SET @Office           = NULLIF(LTRIM(RTRIM(@Office)), N'');
    SET @ProgramName      = NULLIF(LTRIM(RTRIM(@ProgramName)), N'');
    SET @ProgramOfficerId = NULLIF(LTRIM(RTRIM(@ProgramOfficerId)), N'');
    SET @SearchText       = NULLIF(LTRIM(RTRIM(@SearchText)), N'');
    SET @SalesType        = LTRIM(RTRIM(ISNULL(@SalesType, N'All')));
    SET @ReportType       = CASE WHEN LTRIM(RTRIM(ISNULL(@ReportType, N'Summary'))) = N'Details' THEN N'Details' ELSE N'Summary' END;

    CREATE TABLE #SelectedProducts
    (
        ProductName NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY
    );

    IF @ProductList IS NOT NULL AND LTRIM(RTRIM(@ProductList)) <> N'' AND LTRIM(RTRIM(@ProductList)) <> N'All'
    BEGIN
        INSERT INTO #SelectedProducts (ProductName)
        SELECT DISTINCT CAST(LTRIM(RTRIM(value)) AS NVARCHAR(200))
        FROM STRING_SPLIT(@ProductList, ',')
        WHERE NULLIF(LTRIM(RTRIM(value)), N'') IS NOT NULL;
    END

    DECLARE @HasProductFilter BIT = CASE WHEN EXISTS (SELECT 1 FROM #SelectedProducts) THEN 1 ELSE 0 END;

    CREATE TABLE #ThanaProductAgg
    (
        ThanaName   NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL,
        ProductName NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL,
        ProductCode NVARCHAR(100) COLLATE DATABASE_DEFAULT NOT NULL,
        TotalQty    DECIMAL(18, 2) NOT NULL,
        TotalValue  DECIMAL(18, 2) NOT NULL,
        PRIMARY KEY CLUSTERED (ThanaName, ProductName)
    );

    INSERT INTO #ThanaProductAgg (ThanaName, ProductName, ProductCode, TotalQty, TotalValue)
    SELECT
          CAST(LTRIM(RTRIM(S.thana)) AS NVARCHAR(200))   AS ThanaName
        , CAST(LTRIM(RTRIM(S.Product)) AS NVARCHAR(200)) AS ProductName
        , CAST(ISNULL(MAX(NULLIF(LTRIM(RTRIM(S.ProductCode)), N'')), N'') AS NVARCHAR(100)) AS ProductCode
        , CAST(SUM(ISNULL(S.Qty, 0)) AS DECIMAL(18, 2))  AS TotalQty
        , CAST(SUM(ISNULL(S.[Value], 0)) AS DECIMAL(18, 2)) AS TotalValue
    FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo S WITH (NOLOCK)
    WHERE NULLIF(LTRIM(RTRIM(S.thana)), N'') IS NOT NULL
      AND NULLIF(LTRIM(RTRIM(S.Product)), N'') IS NOT NULL
      AND (@FromDate IS NULL OR S.MemoDate >= @FromDate)
      AND (@ToDate IS NULL OR S.MemoDate < DATEADD(DAY, 1, @ToDate))
      AND (@Division IS NULL OR LTRIM(RTRIM(S.division)) = @Division)
      AND (@District IS NULL OR LTRIM(RTRIM(S.district)) = @District)
      AND (@Thana IS NULL OR LTRIM(RTRIM(S.thana)) = @Thana)
      AND (@Office IS NULL OR @Office = N'All' OR LTRIM(RTRIM(S.Office)) = @Office)
      AND (@ProgramName IS NULL OR @ProgramName = N'All' OR LTRIM(RTRIM(S.ProviderType)) = @ProgramName)
      AND (@ProgramOfficerId IS NULL OR @ProgramOfficerId = N'All' OR LTRIM(RTRIM(S.ProgramOfficerID)) = @ProgramOfficerId)
      AND (
            @SalesType = N'All'
            OR (@SalesType = N'PO' AND S.ProgramSales = 'Yes' AND ISNULL(S.other_sales, 0) = 0)
            OR (@SalesType = N'Other' AND ISNULL(S.other_sales, 0) = 1)
          )
      AND (
            @HasProductFilter = 0
            OR LTRIM(RTRIM(S.Product)) IN (SELECT ProductName FROM #SelectedProducts)
          )
      AND (
            @SearchText IS NULL
            OR LTRIM(RTRIM(S.thana)) LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.Product)) LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.ProductCode)) LIKE N'%' + @SearchText + N'%'
          )
    GROUP BY CAST(LTRIM(RTRIM(S.thana)) AS NVARCHAR(200)), CAST(LTRIM(RTRIM(S.Product)) AS NVARCHAR(200));

    CREATE TABLE #MatchedThanas
    (
        SL            BIGINT NOT NULL,
        ThanaName     NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        RowTotal      DECIMAL(18, 2) NOT NULL,
        RowTotalValue DECIMAL(18, 2) NOT NULL
    );

    INSERT INTO #MatchedThanas (SL, ThanaName, RowTotal, RowTotalValue)
    SELECT
          ROW_NUMBER() OVER (ORDER BY A.ThanaName) AS SL
        , A.ThanaName
        , SUM(A.TotalQty) AS RowTotal
        , SUM(A.TotalValue) AS RowTotalValue
    FROM #ThanaProductAgg A
    GROUP BY A.ThanaName
    HAVING (@HasProductFilter = 1 OR SUM(A.TotalQty) <> 0 OR SUM(A.TotalValue) <> 0);

    DECLARE @TotalThanas INT = (SELECT COUNT(*) FROM #MatchedThanas);

    CREATE TABLE #PagedThanas
    (
        SL            BIGINT NOT NULL,
        ThanaName     NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        RowTotal      DECIMAL(18, 2) NOT NULL,
        RowTotalValue DECIMAL(18, 2) NOT NULL
    );

    INSERT INTO #PagedThanas (SL, ThanaName, RowTotal, RowTotalValue)
    SELECT SL, ThanaName, RowTotal, RowTotalValue
    FROM #MatchedThanas
    ORDER BY SL
    OFFSET CASE WHEN @IsExport = 1 THEN 0 ELSE (@PageNumber - 1) * @PageSize END ROWS
    FETCH NEXT CASE WHEN @IsExport = 1 THEN 1000000 ELSE @PageSize END ROWS ONLY;

    -- Result Table 0: Product columns + Column Grand Totals (only needed in Details mode)
    IF @ReportType = N'Summary'
    BEGIN
        SELECT
              CAST(NULL AS NVARCHAR(200)) AS ProductName
            , CAST(NULL AS NVARCHAR(100)) AS ProductCode
            , CAST(0 AS DECIMAL(18, 2))   AS ColumnTotal
            , CAST(0 AS DECIMAL(18, 2))   AS ColumnTotalValue
        WHERE 1 = 0;
    END
    ELSE IF @HasProductFilter = 1
    BEGIN
        SELECT
              SP.ProductName
            , COALESCE(
                  NULLIF(MAX(A.ProductCode), N''),
                  (SELECT TOP 1 NULLIF(LTRIM(RTRIM(S2.ProductCode)), N'')
                   FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo S2 WITH (NOLOCK)
                   WHERE LTRIM(RTRIM(S2.Product)) = SP.ProductName),
                  N''
              ) AS ProductCode
            , ISNULL(SUM(A.TotalQty), 0) AS ColumnTotal
            , ISNULL(SUM(A.TotalValue), 0) AS ColumnTotalValue
        FROM #SelectedProducts SP
        LEFT JOIN #ThanaProductAgg A
            ON A.ProductName = SP.ProductName
           AND EXISTS (SELECT 1 FROM #MatchedThanas MT WHERE MT.ThanaName = A.ThanaName)
        GROUP BY SP.ProductName
        ORDER BY SP.ProductName;
    END
    ELSE
    BEGIN
        SELECT
              A.ProductName
            , MAX(A.ProductCode) AS ProductCode
            , ISNULL(SUM(A.TotalQty), 0) AS ColumnTotal
            , ISNULL(SUM(A.TotalValue), 0) AS ColumnTotalValue
        FROM #ThanaProductAgg A
        INNER JOIN #MatchedThanas MT
            ON MT.ThanaName = A.ThanaName
        GROUP BY A.ProductName
        HAVING SUM(A.TotalQty) <> 0 OR SUM(A.TotalValue) <> 0
        ORDER BY A.ProductName;
    END

    -- Result Table 1: Paged Thanas
    SELECT
          PT.SL
        , PT.ThanaName
        , PT.RowTotal
        , PT.RowTotalValue
        , @TotalThanas AS TotalCount
    FROM #PagedThanas PT
    ORDER BY PT.SL;

    -- Result Table 2: Cell Volume & Value only for Paged Thanas (only needed in Details mode)
    IF @ReportType = N'Summary'
    BEGIN
        SELECT
              CAST(NULL AS NVARCHAR(200)) AS ThanaName
            , CAST(NULL AS NVARCHAR(200)) AS ProductName
            , CAST(0 AS DECIMAL(18, 2))   AS TotalQty
            , CAST(0 AS DECIMAL(18, 2))   AS TotalValue
        WHERE 1 = 0;
    END
    ELSE
    BEGIN
        SELECT
              A.ThanaName
            , A.ProductName
            , A.TotalQty
            , A.TotalValue
        FROM #ThanaProductAgg A
        INNER JOIN #PagedThanas PT
            ON PT.ThanaName = A.ThanaName;
    END

    -- Result Table 3: Grand Summary
    SELECT
          ISNULL(SUM(MT.RowTotal), 0) AS GrandTotalQty
        , ISNULL(SUM(MT.RowTotalValue), 0) AS GrandTotalValue
        , @TotalThanas AS TotalThanas
    FROM #MatchedThanas MT;

    DROP TABLE #SelectedProducts;
    DROP TABLE #ThanaProductAgg;
    DROP TABLE #MatchedThanas;
    DROP TABLE #PagedThanas;
END
GO
