USE [EPROGRAMDB_SMC];
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_POSalesAnalysisReport_GetFilters]
AS
BEGIN
    SET NOCOUNT ON;

    -- Single-pass compact distinct snapshot across PO sales rows in tbleSalesSalesInfo (normalized Office via OfficeCode)
    SELECT DISTINCT
          CAST(
            CASE LTRIM(RTRIM(OfficeCode))
                WHEN N'2018' THEN N'Dhaka East'
                WHEN N'2019' THEN N'Dhaka West'
                WHEN N'2020' THEN N'Mymensingh'
                WHEN N'2021' THEN N'Cumilla'
                WHEN N'2022' THEN N'Chattogram'
                WHEN N'2023' THEN N'Sylhet'
                WHEN N'2024' THEN N'Khulna'
                WHEN N'2025' THEN N'Kushtia'
                WHEN N'2026' THEN N'Barishal'
                WHEN N'2027' THEN N'Bogura'
                WHEN N'2028' THEN N'Rajshahi'
                WHEN N'2029' THEN N'Rangpur'
                ELSE NULLIF(LTRIM(RTRIM(REPLACE(ISNULL(Office, N''), N' Sales Office', N''))), N'')
            END AS NVARCHAR(120)
          ) AS Office
        , CAST(NULLIF(LTRIM(RTRIM(Product)), N'') AS NVARCHAR(150))     AS Product
        , CAST(NULLIF(LTRIM(RTRIM(ProductCode)), N'') AS NVARCHAR(60))  AS ProductCode
    INTO #FilterSrc
    FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo WITH (NOLOCK)
    WHERE NULLIF(LTRIM(RTRIM(ProgramOfficerID)), N'') IS NOT NULL
      AND NULLIF(LTRIM(RTRIM(ProgramOfficer)), N'') IS NOT NULL
    OPTION (MAX_GRANT_PERCENT = 5);

    -- Table 0: Offices
    SELECT DISTINCT Office
    FROM #FilterSrc
    WHERE Office IS NOT NULL
    ORDER BY Office;

    -- Table 1: Product Categories (used in Product Filter Company/Category dropdown)
    SELECT DISTINCT
          CAST(NULLIF(LTRIM(RTRIM(M.ProductCategory)), N'') AS NVARCHAR(120)) AS Category
    FROM #FilterSrc F
    INNER JOIN EProgramIntegration_DB.dbo.tbl_eSales_ProductMaterialInfoIntrigration M WITH (NOLOCK)
        ON LTRIM(RTRIM(M.ProductCode)) = F.ProductCode
    WHERE F.Product IS NOT NULL
      AND NULLIF(LTRIM(RTRIM(M.ProductCategory)), N'') IS NOT NULL
    ORDER BY Category;

    -- Table 2: Products with ProductCode and Category
    SELECT
          F.Product
        , MAX(F.ProductCode) AS ProductCode
        , ISNULL(MAX(NULLIF(LTRIM(RTRIM(M.ProductCategory)), N'')), N'') AS Category
    FROM #FilterSrc F
    LEFT JOIN EProgramIntegration_DB.dbo.tbl_eSales_ProductMaterialInfoIntrigration M WITH (NOLOCK)
        ON LTRIM(RTRIM(M.ProductCode)) = F.ProductCode
    WHERE F.Product IS NOT NULL
    GROUP BY F.Product
    ORDER BY F.Product;

    DROP TABLE #FilterSrc;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_POSalesAnalysisReport_GetList]
(
      @FromDate    DATE          = NULL
    , @ToDate      DATE          = NULL
    , @RowBy       NVARCHAR(20)  = N'Area'      -- Area | Month | District | Thana
    , @ColumnBy    NVARCHAR(20)  = N'Product'   -- Product | National
    , @UnitType    NVARCHAR(20)  = N'SalesUnit' -- SalesUnit | BaseUnit
    , @OfficeList  NVARCHAR(MAX) = NULL
    , @POGroups    NVARCHAR(500) = NULL         -- Comma-separated: POTSD_POFO_POCM,POMMS,SO_SPO,PO_VSP
    , @ProductList NVARCHAR(MAX) = NULL
    , @SearchText  NVARCHAR(200) = NULL
    , @PageNumber  INT           = 1
    , @PageSize    INT           = 10
    , @IsExport    BIT           = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize IS NULL OR @PageSize < 1 SET @PageSize = 10;

    SET @RowBy      = CASE LTRIM(RTRIM(ISNULL(@RowBy, N'Area')))
                        WHEN N'Month' THEN N'Month'
                        WHEN N'District' THEN N'District'
                        WHEN N'Thana' THEN N'Thana'
                        ELSE N'Area'
                      END;
    SET @ColumnBy   = CASE WHEN LTRIM(RTRIM(ISNULL(@ColumnBy, N'Product'))) = N'National' THEN N'National' ELSE N'Product' END;
    SET @UnitType   = CASE WHEN LTRIM(RTRIM(ISNULL(@UnitType, N'SalesUnit'))) = N'BaseUnit' THEN N'BaseUnit' ELSE N'SalesUnit' END;
    SET @SearchText = NULLIF(LTRIM(RTRIM(@SearchText)), N'');

    -- Parse Office filter
    CREATE TABLE #SelectedOffices
    (
        OfficeName NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY
    );
    IF @OfficeList IS NOT NULL AND LTRIM(RTRIM(@OfficeList)) <> N'' AND LTRIM(RTRIM(@OfficeList)) <> N'All'
    BEGIN
        INSERT INTO #SelectedOffices (OfficeName)
        SELECT DISTINCT CAST(LTRIM(RTRIM(value)) AS NVARCHAR(120))
        FROM STRING_SPLIT(@OfficeList, ',')
        WHERE NULLIF(LTRIM(RTRIM(value)), N'') IS NOT NULL;
    END
    DECLARE @HasOfficeFilter BIT = CASE WHEN EXISTS (SELECT 1 FROM #SelectedOffices) THEN 1 ELSE 0 END;

    -- Parse Product filter
    CREATE TABLE #SelectedProducts
    (
        ProductName NVARCHAR(150) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY
    );
    IF @ProductList IS NOT NULL AND LTRIM(RTRIM(@ProductList)) <> N'' AND LTRIM(RTRIM(@ProductList)) <> N'All'
    BEGIN
        INSERT INTO #SelectedProducts (ProductName)
        SELECT DISTINCT CAST(LTRIM(RTRIM(value)) AS NVARCHAR(150))
        FROM STRING_SPLIT(@ProductList, ',')
        WHERE NULLIF(LTRIM(RTRIM(value)), N'') IS NOT NULL;
    END
    DECLARE @HasProductFilter BIT = CASE WHEN EXISTS (SELECT 1 FROM #SelectedProducts) THEN 1 ELSE 0 END;

    -- Parse PO Group checkboxes
    DECLARE @HasPOGroupFilter BIT = CASE WHEN @POGroups IS NOT NULL AND LTRIM(RTRIM(@POGroups)) <> N'' AND LTRIM(RTRIM(@POGroups)) <> N'All' THEN 1 ELSE 0 END;
    DECLARE @IncPOFO BIT = 0, @IncPOMMS BIT = 0, @IncSOSPO BIT = 0, @IncPOVSP BIT = 0;

    IF @HasPOGroupFilter = 1
    BEGIN
        SELECT
            @IncPOFO  = MAX(CASE WHEN LTRIM(RTRIM(value)) = N'POTSD_POFO_POCM' THEN 1 ELSE 0 END),
            @IncPOMMS = MAX(CASE WHEN LTRIM(RTRIM(value)) = N'POMMS'           THEN 1 ELSE 0 END),
            @IncSOSPO = MAX(CASE WHEN LTRIM(RTRIM(value)) = N'SO_SPO'          THEN 1 ELSE 0 END),
            @IncPOVSP = MAX(CASE WHEN LTRIM(RTRIM(value)) = N'PO_VSP'          THEN 1 ELSE 0 END)
        FROM STRING_SPLIT(@POGroups, ',');
    END

    CREATE TABLE #AllowedPOs
    (
        ProgramOfficerID NVARCHAR(60) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        POGroupTag       NVARCHAR(40) COLLATE DATABASE_DEFAULT NOT NULL
    );

    IF @HasPOGroupFilter = 1
    BEGIN
        INSERT INTO #AllowedPOs (ProgramOfficerID, POGroupTag)
        SELECT DISTINCT
              CAST(LTRIM(RTRIM(S.ProgramOfficerID)) AS NVARCHAR(60))
            , CAST(
                CASE
                    WHEN D.DesignationName IN (N'PO-FO', N'PO-CM', N'PO-TSD') THEN N'POTSD_POFO_POCM'
                    WHEN D.DesignationName = N'PO-MMS' OR S.ProgramOfficer LIKE N'%(POMMS)%' THEN N'POMMS'
                    WHEN D.DesignationName = N'PO-VSP' THEN N'PO_VSP'
                    ELSE N'SO_SPO'
                END AS NVARCHAR(40)
              ) AS POGroupTag
        FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo S WITH (NOLOCK)
        LEFT JOIN dbo.tbl_Auth_User U WITH (NOLOCK)
            ON LTRIM(RTRIM(U.UserCode)) = LTRIM(RTRIM(S.ProgramOfficerID))
        LEFT JOIN dbo.tbl_HRM_Designation D WITH (NOLOCK)
            ON D.DesignationId = U.DesignationId
        WHERE NULLIF(LTRIM(RTRIM(S.ProgramOfficerID)), N'') IS NOT NULL
          AND NULLIF(LTRIM(RTRIM(S.ProgramOfficer)), N'') IS NOT NULL
        OPTION (MAX_GRANT_PERCENT = 5);

        DELETE FROM #AllowedPOs
        WHERE NOT (
               (@IncPOFO  = 1 AND POGroupTag = N'POTSD_POFO_POCM')
            OR (@IncPOMMS = 1 AND POGroupTag = N'POMMS')
            OR (@IncPOVSP = 1 AND POGroupTag = N'PO_VSP')
            OR (@IncSOSPO = 1 AND POGroupTag = N'SO_SPO')
        );
    END

    -- Product conversion map for Base Unit
    CREATE TABLE #ProdConv
    (
        ProductCode NVARCHAR(60) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        ConvFactor  DECIMAL(18, 4) NOT NULL
    );

    IF @UnitType = N'BaseUnit'
    BEGIN
        INSERT INTO #ProdConv (ProductCode, ConvFactor)
        SELECT
              CAST(LTRIM(RTRIM(ProductCode)) AS NVARCHAR(60))
            , ISNULL(NULLIF(MAX(convertion), 0), 1)
        FROM EProgramIntegration_DB.dbo.tbl_eSales_ProductMaterialInfoIntrigration WITH (NOLOCK)
        WHERE NULLIF(LTRIM(RTRIM(ProductCode)), N'') IS NOT NULL
        GROUP BY CAST(LTRIM(RTRIM(ProductCode)) AS NVARCHAR(60));
    END

    -- Fast National (Column = By National) path
    IF @ColumnBy = N'National'
    BEGIN
        CREATE TABLE #NatOutletAgg
        (
            RowDim           NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL,
            RowSort          NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL,
            ProgramOfficerID NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
            POName           NVARCHAR(150) COLLATE DATABASE_DEFAULT NOT NULL,
            OutletKey        NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
            TotalQty         DECIMAL(18, 2) NOT NULL,
            TotalVal         DECIMAL(18, 2) NOT NULL,
            CallCount        INT NOT NULL
        );

        INSERT INTO #NatOutletAgg (RowDim, RowSort, ProgramOfficerID, POName, OutletKey, TotalQty, TotalVal, CallCount)
        SELECT
              CAST(
                CASE @RowBy
                    WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'N/A')
                    WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'N/A')
                    WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'N/A')
                    ELSE                  NOF.NormOffice
                END AS NVARCHAR(120)
              ) AS RowDim
            , CAST(
                CASE @RowBy
                    WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'9999-99')
                    WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'ZZZ')
                    WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'ZZZ')
                    ELSE                  CASE WHEN NOF.NormOffice = N'N/A' THEN N'ZZZ' ELSE NOF.NormOffice END
                END AS NVARCHAR(120)
              ) AS RowSort
            , CAST(LTRIM(RTRIM(S.ProgramOfficerID)) AS NVARCHAR(60))
            , CAST(MAX(LTRIM(RTRIM(S.ProgramOfficer))) AS NVARCHAR(150))
            , CAST(ISNULL(NULLIF(LTRIM(RTRIM(S.OutletID)), N''), N'') AS NVARCHAR(60))
            , CAST(SUM(ISNULL(S.Qty, 0) * CASE WHEN @UnitType = N'BaseUnit' THEN ISNULL(PC.ConvFactor, 1) ELSE 1 END) AS DECIMAL(18, 2))
            , CAST(SUM(ISNULL(S.[Value], 0)) AS DECIMAL(18, 2))
            , COUNT(*)
        FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo S WITH (NOLOCK)
        CROSS APPLY (
            SELECT ISNULL(
                CASE LTRIM(RTRIM(S.OfficeCode))
                    WHEN N'2018' THEN N'Dhaka East'
                    WHEN N'2019' THEN N'Dhaka West'
                    WHEN N'2020' THEN N'Mymensingh'
                    WHEN N'2021' THEN N'Cumilla'
                    WHEN N'2022' THEN N'Chattogram'
                    WHEN N'2023' THEN N'Sylhet'
                    WHEN N'2024' THEN N'Khulna'
                    WHEN N'2025' THEN N'Kushtia'
                    WHEN N'2026' THEN N'Barishal'
                    WHEN N'2027' THEN N'Bogura'
                    WHEN N'2028' THEN N'Rajshahi'
                    WHEN N'2029' THEN N'Rangpur'
                    ELSE NULLIF(LTRIM(RTRIM(REPLACE(ISNULL(S.Office, N''), N' Sales Office', N''))), N'')
                END,
                N'N/A'
            ) AS NormOffice
        ) NOF
        LEFT JOIN #ProdConv PC
            ON @UnitType = N'BaseUnit'
           AND PC.ProductCode = LTRIM(RTRIM(S.ProductCode))
        WHERE NULLIF(LTRIM(RTRIM(S.ProgramOfficerID)), N'') IS NOT NULL
          AND NULLIF(LTRIM(RTRIM(S.ProgramOfficer)), N'') IS NOT NULL
          AND NULLIF(LTRIM(RTRIM(S.Product)), N'') IS NOT NULL
          AND (@FromDate IS NULL OR S.MemoDate >= @FromDate)
          AND (@ToDate IS NULL OR S.MemoDate < DATEADD(DAY, 1, @ToDate))
          AND (@HasPOGroupFilter = 0 OR LTRIM(RTRIM(S.ProgramOfficerID)) IN (SELECT ProgramOfficerID FROM #AllowedPOs))
          AND (@HasOfficeFilter = 0 OR NOF.NormOffice IN (SELECT OfficeName FROM #SelectedOffices))
          AND (@HasProductFilter = 0 OR LTRIM(RTRIM(S.Product)) IN (SELECT ProductName FROM #SelectedProducts))
          AND (
                @SearchText IS NULL
                OR NOF.NormOffice LIKE N'%' + @SearchText + N'%'
                OR LTRIM(RTRIM(S.Office)) LIKE N'%' + @SearchText + N'%'
                OR LTRIM(RTRIM(S.district)) LIKE N'%' + @SearchText + N'%'
                OR LTRIM(RTRIM(S.thana)) LIKE N'%' + @SearchText + N'%'
                OR LTRIM(RTRIM(S.ProgramOfficer)) LIKE N'%' + @SearchText + N'%'
              )
        GROUP BY
              CAST(
                CASE @RowBy
                    WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'N/A')
                    WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'N/A')
                    WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'N/A')
                    ELSE                  NOF.NormOffice
                END AS NVARCHAR(120)
              )
            , CAST(
                CASE @RowBy
                    WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'9999-99')
                    WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'ZZZ')
                    WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'ZZZ')
                    ELSE                  CASE WHEN NOF.NormOffice = N'N/A' THEN N'ZZZ' ELSE NOF.NormOffice END
                END AS NVARCHAR(120)
              )
            , CAST(LTRIM(RTRIM(S.ProgramOfficerID)) AS NVARCHAR(60))
            , CAST(ISNULL(NULLIF(LTRIM(RTRIM(S.OutletID)), N''), N'') AS NVARCHAR(60))
        OPTION (MAX_GRANT_PERCENT = 5);

        CREATE TABLE #NatMatchedPOs
        (
            SL               BIGINT NOT NULL,
            RowDim           NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL,
            ProgramOfficerID NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
            POName           NVARCHAR(150) COLLATE DATABASE_DEFAULT NOT NULL,
            RowTotalQty      DECIMAL(18, 2) NOT NULL,
            RowTotalValue    DECIMAL(18, 2) NOT NULL,
            RowTotalOC       INT NOT NULL,
            RowTotalEC       INT NOT NULL,
            PRIMARY KEY CLUSTERED (RowDim, ProgramOfficerID)
        );

        INSERT INTO #NatMatchedPOs (SL, RowDim, ProgramOfficerID, POName, RowTotalQty, RowTotalValue, RowTotalOC, RowTotalEC)
        SELECT
              ROW_NUMBER() OVER (ORDER BY MAX(F.RowSort) ASC, F.RowDim ASC, MAX(F.POName) ASC, F.ProgramOfficerID ASC) AS SL
            , F.RowDim
            , F.ProgramOfficerID
            , MAX(F.POName) AS POName
            , SUM(F.TotalQty) AS RowTotalQty
            , SUM(F.TotalVal) AS RowTotalValue
            , COUNT(DISTINCT NULLIF(F.OutletKey, N'')) AS RowTotalOC
            , SUM(F.CallCount) AS RowTotalEC
        FROM #NatOutletAgg F
        GROUP BY F.RowDim, F.ProgramOfficerID
        HAVING (@HasProductFilter = 1 OR SUM(F.TotalQty) <> 0 OR SUM(F.TotalVal) <> 0)
        OPTION (MAX_GRANT_PERCENT = 5);

        DECLARE @NatTotalPOs INT = (SELECT COUNT(*) FROM #NatMatchedPOs);

        -- Table 0: empty product schema
        SELECT
              CAST(NULL AS NVARCHAR(150)) AS ProductName
            , CAST(NULL AS NVARCHAR(60))  AS ProductCode
            , CAST(0 AS DECIMAL(18, 2))   AS ColumnTotalQty
            , CAST(0 AS DECIMAL(18, 2))   AS ColumnTotalValue
            , CAST(0 AS INT)              AS ColumnTotalOC
            , CAST(0 AS INT)              AS ColumnTotalEC
        WHERE 1 = 0;

        -- Table 1: Paged Rows
        SELECT
              MP.SL
            , MP.RowDim
            , MP.ProgramOfficerID
            , MP.POName
            , MP.RowTotalQty
            , MP.RowTotalValue
            , MP.RowTotalOC
            , MP.RowTotalEC
            , @NatTotalPOs AS TotalCount
        FROM #NatMatchedPOs MP
        ORDER BY MP.SL
        OFFSET CASE WHEN @IsExport = 1 THEN 0 ELSE (@PageNumber - 1) * @PageSize END ROWS
        FETCH NEXT CASE WHEN @IsExport = 1 THEN 1000000 ELSE @PageSize END ROWS ONLY;

        -- Table 2: empty cell schema
        SELECT
              CAST(NULL AS NVARCHAR(120)) AS RowDim
            , CAST(NULL AS NVARCHAR(60))  AS ProgramOfficerID
            , CAST(NULL AS NVARCHAR(150)) AS ProductName
            , CAST(0 AS DECIMAL(18, 2))   AS TotalQty
            , CAST(0 AS DECIMAL(18, 2))   AS TotalValue
            , CAST(0 AS INT)              AS TotalOC
            , CAST(0 AS INT)              AS TotalEC
        WHERE 1 = 0;

        -- Table 3: Grand Summary
        SELECT
              ISNULL(SUM(F.TotalQty), 0) AS GrandTotalQty
            , ISNULL(SUM(F.TotalVal), 0) AS GrandTotalValue
            , COUNT(DISTINCT NULLIF(F.OutletKey, N'')) AS GrandTotalOC
            , ISNULL(SUM(F.CallCount), 0) AS GrandTotalEC
            , @NatTotalPOs AS TotalRows
        FROM #NatOutletAgg F
        INNER JOIN #NatMatchedPOs MP
            ON MP.RowDim = F.RowDim AND MP.ProgramOfficerID = F.ProgramOfficerID
        OPTION (MAX_GRANT_PERCENT = 5);

        DROP TABLE #SelectedOffices;
        DROP TABLE #SelectedProducts;
        DROP TABLE #AllowedPOs;
        DROP TABLE #ProdConv;
        DROP TABLE #NatOutletAgg;
        DROP TABLE #NatMatchedPOs;
        RETURN;
    END

    -- By Product matrix path (lightweight (RowDim, PO, Product, Outlet) grain)
    CREATE TABLE #POProductOutletAgg
    (
        RowDim           NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL,
        RowSort          NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL,
        ProgramOfficerID NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
        POName           NVARCHAR(150) COLLATE DATABASE_DEFAULT NOT NULL,
        ProductName      NVARCHAR(150) COLLATE DATABASE_DEFAULT NOT NULL,
        ProductCode      NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
        OutletKey        NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
        TotalQty         DECIMAL(18, 2) NOT NULL,
        TotalVal         DECIMAL(18, 2) NOT NULL,
        CallCount        INT NOT NULL
    );

    INSERT INTO #POProductOutletAgg (RowDim, RowSort, ProgramOfficerID, POName, ProductName, ProductCode, OutletKey, TotalQty, TotalVal, CallCount)
    SELECT
          CAST(
            CASE @RowBy
                WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'N/A')
                WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'N/A')
                WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'N/A')
                ELSE                  NOF.NormOffice
            END AS NVARCHAR(120)
          ) AS RowDim
        , CAST(
            CASE @RowBy
                WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'9999-99')
                WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'ZZZ')
                WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'ZZZ')
                ELSE                  CASE WHEN NOF.NormOffice = N'N/A' THEN N'ZZZ' ELSE NOF.NormOffice END
            END AS NVARCHAR(120)
          ) AS RowSort
        , CAST(LTRIM(RTRIM(S.ProgramOfficerID)) AS NVARCHAR(60))
        , CAST(MAX(LTRIM(RTRIM(S.ProgramOfficer))) AS NVARCHAR(150))
        , CAST(LTRIM(RTRIM(S.Product)) AS NVARCHAR(150))
        , CAST(ISNULL(MAX(NULLIF(LTRIM(RTRIM(S.ProductCode)), N'')), N'') AS NVARCHAR(60))
        , CAST(ISNULL(NULLIF(LTRIM(RTRIM(S.OutletID)), N''), N'') AS NVARCHAR(60))
        , CAST(SUM(ISNULL(S.Qty, 0) * CASE WHEN @UnitType = N'BaseUnit' THEN ISNULL(PC.ConvFactor, 1) ELSE 1 END) AS DECIMAL(18, 2))
        , CAST(SUM(ISNULL(S.[Value], 0)) AS DECIMAL(18, 2))
        , COUNT(*)
    FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo S WITH (NOLOCK)
    CROSS APPLY (
        SELECT ISNULL(
            CASE LTRIM(RTRIM(S.OfficeCode))
                WHEN N'2018' THEN N'Dhaka East'
                WHEN N'2019' THEN N'Dhaka West'
                WHEN N'2020' THEN N'Mymensingh'
                WHEN N'2021' THEN N'Cumilla'
                WHEN N'2022' THEN N'Chattogram'
                WHEN N'2023' THEN N'Sylhet'
                WHEN N'2024' THEN N'Khulna'
                WHEN N'2025' THEN N'Kushtia'
                WHEN N'2026' THEN N'Barishal'
                WHEN N'2027' THEN N'Bogura'
                WHEN N'2028' THEN N'Rajshahi'
                WHEN N'2029' THEN N'Rangpur'
                ELSE NULLIF(LTRIM(RTRIM(REPLACE(ISNULL(S.Office, N''), N' Sales Office', N''))), N'')
            END,
            N'N/A'
        ) AS NormOffice
    ) NOF
    LEFT JOIN #ProdConv PC
        ON @UnitType = N'BaseUnit'
       AND PC.ProductCode = LTRIM(RTRIM(S.ProductCode))
    WHERE NULLIF(LTRIM(RTRIM(S.ProgramOfficerID)), N'') IS NOT NULL
      AND NULLIF(LTRIM(RTRIM(S.ProgramOfficer)), N'') IS NOT NULL
      AND NULLIF(LTRIM(RTRIM(S.Product)), N'') IS NOT NULL
      AND (@FromDate IS NULL OR S.MemoDate >= @FromDate)
      AND (@ToDate IS NULL OR S.MemoDate < DATEADD(DAY, 1, @ToDate))
      AND (@HasPOGroupFilter = 0 OR LTRIM(RTRIM(S.ProgramOfficerID)) IN (SELECT ProgramOfficerID FROM #AllowedPOs))
      AND (@HasOfficeFilter = 0 OR NOF.NormOffice IN (SELECT OfficeName FROM #SelectedOffices))
      AND (@HasProductFilter = 0 OR LTRIM(RTRIM(S.Product)) IN (SELECT ProductName FROM #SelectedProducts))
      AND (
            @SearchText IS NULL
            OR NOF.NormOffice LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.Office)) LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.district)) LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.thana)) LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.ProgramOfficer)) LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.Product)) LIKE N'%' + @SearchText + N'%'
            OR LTRIM(RTRIM(S.ProductCode)) LIKE N'%' + @SearchText + N'%'
          )
    GROUP BY
          CAST(
            CASE @RowBy
                WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'N/A')
                WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'N/A')
                WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'N/A')
                ELSE                  NOF.NormOffice
            END AS NVARCHAR(120)
          )
        , CAST(
            CASE @RowBy
                WHEN N'Month'    THEN ISNULL(CONVERT(NVARCHAR(7), S.MemoDate, 120), N'9999-99')
                WHEN N'District' THEN ISNULL(NULLIF(LTRIM(RTRIM(S.district)), N''), N'ZZZ')
                WHEN N'Thana'    THEN ISNULL(NULLIF(LTRIM(RTRIM(S.thana)), N''), N'ZZZ')
                ELSE                  CASE WHEN NOF.NormOffice = N'N/A' THEN N'ZZZ' ELSE NOF.NormOffice END
            END AS NVARCHAR(120)
          )
        , CAST(LTRIM(RTRIM(S.ProgramOfficerID)) AS NVARCHAR(60))
        , CAST(LTRIM(RTRIM(S.Product)) AS NVARCHAR(150))
        , CAST(ISNULL(NULLIF(LTRIM(RTRIM(S.OutletID)), N''), N'') AS NVARCHAR(60))
    OPTION (MAX_GRANT_PERCENT = 5);

    CREATE TABLE #MatchedPOs
    (
        SL               BIGINT NOT NULL,
        RowDim           NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL,
        ProgramOfficerID NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
        POName           NVARCHAR(150) COLLATE DATABASE_DEFAULT NOT NULL,
        RowTotalQty      DECIMAL(18, 2) NOT NULL,
        RowTotalValue    DECIMAL(18, 2) NOT NULL,
        RowTotalOC       INT NOT NULL,
        RowTotalEC       INT NOT NULL,
        PRIMARY KEY CLUSTERED (RowDim, ProgramOfficerID)
    );

    INSERT INTO #MatchedPOs (SL, RowDim, ProgramOfficerID, POName, RowTotalQty, RowTotalValue, RowTotalOC, RowTotalEC)
    SELECT
          ROW_NUMBER() OVER (ORDER BY MAX(F.RowSort) ASC, F.RowDim ASC, MAX(F.POName) ASC, F.ProgramOfficerID ASC) AS SL
        , F.RowDim
        , F.ProgramOfficerID
        , MAX(F.POName) AS POName
        , SUM(F.TotalQty) AS RowTotalQty
        , SUM(F.TotalVal) AS RowTotalValue
        , COUNT(DISTINCT NULLIF(F.OutletKey, N'')) AS RowTotalOC
        , SUM(F.CallCount) AS RowTotalEC
    FROM #POProductOutletAgg F
    GROUP BY F.RowDim, F.ProgramOfficerID
    HAVING (@HasProductFilter = 1 OR SUM(F.TotalQty) <> 0 OR SUM(F.TotalVal) <> 0)
    OPTION (MAX_GRANT_PERCENT = 5);

    DECLARE @TotalRows INT = (SELECT COUNT(*) FROM #MatchedPOs);

    CREATE TABLE #PagedPOs
    (
        SL               BIGINT NOT NULL,
        RowDim           NVARCHAR(120) COLLATE DATABASE_DEFAULT NOT NULL,
        ProgramOfficerID NVARCHAR(60)  COLLATE DATABASE_DEFAULT NOT NULL,
        POName           NVARCHAR(150) COLLATE DATABASE_DEFAULT NOT NULL,
        RowTotalQty      DECIMAL(18, 2) NOT NULL,
        RowTotalValue    DECIMAL(18, 2) NOT NULL,
        RowTotalOC       INT NOT NULL,
        RowTotalEC       INT NOT NULL,
        PRIMARY KEY CLUSTERED (RowDim, ProgramOfficerID)
    );

    INSERT INTO #PagedPOs (SL, RowDim, ProgramOfficerID, POName, RowTotalQty, RowTotalValue, RowTotalOC, RowTotalEC)
    SELECT SL, RowDim, ProgramOfficerID, POName, RowTotalQty, RowTotalValue, RowTotalOC, RowTotalEC
    FROM #MatchedPOs
    ORDER BY SL
    OFFSET CASE WHEN @IsExport = 1 THEN 0 ELSE (@PageNumber - 1) * @PageSize END ROWS
    FETCH NEXT CASE WHEN @IsExport = 1 THEN 1000000 ELSE @PageSize END ROWS ONLY;

    -- Table 0: Dynamic product columns & Column Totals
    IF @HasProductFilter = 1
    BEGIN
        SELECT
              SP.ProductName
            , COALESCE(
                  NULLIF(MAX(F.ProductCode), N''),
                  (SELECT TOP 1 NULLIF(LTRIM(RTRIM(S2.ProductCode)), N'')
                   FROM EProgramIntegration_DB.dbo.tbleSalesSalesInfo S2 WITH (NOLOCK)
                   WHERE LTRIM(RTRIM(S2.Product)) = SP.ProductName),
                  N''
              ) AS ProductCode
            , ISNULL(SUM(F.TotalQty), 0) AS ColumnTotalQty
            , ISNULL(SUM(F.TotalVal), 0) AS ColumnTotalValue
            , COUNT(DISTINCT NULLIF(F.OutletKey, N'')) AS ColumnTotalOC
            , ISNULL(SUM(F.CallCount), 0) AS ColumnTotalEC
        FROM #SelectedProducts SP
        LEFT JOIN #POProductOutletAgg F
            ON F.ProductName = SP.ProductName
           AND EXISTS (
                   SELECT 1 FROM #MatchedPOs MP
                   WHERE MP.RowDim = F.RowDim AND MP.ProgramOfficerID = F.ProgramOfficerID
               )
        GROUP BY SP.ProductName
        ORDER BY SP.ProductName
        OPTION (MAX_GRANT_PERCENT = 5);
    END
    ELSE
    BEGIN
        SELECT
              F.ProductName
            , MAX(F.ProductCode) AS ProductCode
            , ISNULL(SUM(F.TotalQty), 0) AS ColumnTotalQty
            , ISNULL(SUM(F.TotalVal), 0) AS ColumnTotalValue
            , COUNT(DISTINCT NULLIF(F.OutletKey, N'')) AS ColumnTotalOC
            , ISNULL(SUM(F.CallCount), 0) AS ColumnTotalEC
        FROM #POProductOutletAgg F
        INNER JOIN #MatchedPOs MP
            ON MP.RowDim = F.RowDim AND MP.ProgramOfficerID = F.ProgramOfficerID
        GROUP BY F.ProductName
        HAVING SUM(F.TotalQty) <> 0 OR SUM(F.TotalVal) <> 0
        ORDER BY F.ProductName
        OPTION (MAX_GRANT_PERCENT = 5);
    END

    -- Table 1: Paged POs
    SELECT
          PP.SL
        , PP.RowDim
        , PP.ProgramOfficerID
        , PP.POName
        , PP.RowTotalQty
        , PP.RowTotalValue
        , PP.RowTotalOC
        , PP.RowTotalEC
        , @TotalRows AS TotalCount
    FROM #PagedPOs PP
    ORDER BY PP.SL;

    -- Table 2: Cell metrics for Paged POs
    SELECT
          F.RowDim
        , F.ProgramOfficerID
        , F.ProductName
        , SUM(F.TotalQty) AS TotalQty
        , SUM(F.TotalVal) AS TotalValue
        , COUNT(DISTINCT NULLIF(F.OutletKey, N'')) AS TotalOC
        , SUM(F.CallCount) AS TotalEC
    FROM #POProductOutletAgg F
    INNER JOIN #PagedPOs PP
        ON PP.RowDim = F.RowDim AND PP.ProgramOfficerID = F.ProgramOfficerID
    GROUP BY F.RowDim, F.ProgramOfficerID, F.ProductName
    OPTION (MAX_GRANT_PERCENT = 5);

    -- Table 3: Grand Summary
    SELECT
          ISNULL(SUM(F.TotalQty), 0) AS GrandTotalQty
        , ISNULL(SUM(F.TotalVal), 0) AS GrandTotalValue
        , COUNT(DISTINCT NULLIF(F.OutletKey, N'')) AS GrandTotalOC
        , ISNULL(SUM(F.CallCount), 0) AS GrandTotalEC
        , @TotalRows AS TotalRows
    FROM #POProductOutletAgg F
    INNER JOIN #MatchedPOs MP
        ON MP.RowDim = F.RowDim AND MP.ProgramOfficerID = F.ProgramOfficerID
    OPTION (MAX_GRANT_PERCENT = 5);

    DROP TABLE #SelectedOffices;
    DROP TABLE #SelectedProducts;
    DROP TABLE #AllowedPOs;
    DROP TABLE #ProdConv;
    DROP TABLE #POProductOutletAgg;
    DROP TABLE #MatchedPOs;
    DROP TABLE #PagedPOs;
END
GO
