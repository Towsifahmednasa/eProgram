USE [EPROGRAMDB_SMC];
GO

BEGIN TRANSACTION;

-- ১. 'Report' প্যারেন্ট মেনু আইডি ও ModuleId নেওয়া
DECLARE @ReportParentId INT;
DECLARE @ModuleId INT;

SELECT TOP 1
    @ReportParentId = SL,
    @ModuleId = ISNULL(ModuleId, 14)
FROM dbo.tblMainMenu
WHERE ManuName = N'Report'
  AND ISNULL(ParantId, 0) = 0
  AND IsMVC = 1
  AND IsActive = 1
ORDER BY SL;

IF (@ReportParentId IS NULL)
BEGIN
    SET @ReportParentId = 169;
    SET @ModuleId = 14;
END

DECLARE @NewMenuId INT;
SELECT TOP 1 @NewMenuId = SL
FROM dbo.tblMainMenu
WHERE ControllerName = 'POSalesAnalysisReport'
  AND ActionName = 'POSalesAnalysisReportList';

-- ২. না থাকলে নতুন 'PO Sales Analysis Report' মেনু যুক্ত করা
IF (@NewMenuId IS NULL)
BEGIN
    DECLARE @NextMenuSL INT;
    SELECT @NextMenuSL = ISNULL(MAX(MenuSL), 0) + 1
    FROM dbo.tblMainMenu
    WHERE ParantId = @ReportParentId
      AND IsActive = 1;

    INSERT INTO dbo.tblMainMenu (
        MenuSL, SubMenuSL, ManuName, ControllerName, ActionName,
        ModuleId, MenuStep, ParantId, MenuTypeId, IsMVC, IsActive
    )
    VALUES (
        @NextMenuSL, 0, N'PO Sales Analysis Report', 'POSalesAnalysisReport', 'POSalesAnalysisReportList',
        @ModuleId, 2, @ReportParentId, 1, 1, 1
    );

    SET @NewMenuId = SCOPE_IDENTITY();
END

-- ৩. Admin (RoleId = 1) রোলের জন্য পারমিশন যুক্ত করা (না থাকলে)
INSERT INTO dbo.tbl_MenuGroupDetail (MenuGroupMasterId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
SELECT DISTINCT
    gm.MenuGroupMasterId,
    @NewMenuId,
    1 AS CanView,
    1 AS CanAdd,
    1 AS CanEdit,
    0 AS CanDelete
FROM dbo.tbl_MenuGroupMaster gm
WHERE gm.IsActive = 1
  AND gm.RoleId = 1
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.tbl_MenuGroupDetail d
      WHERE d.MenuGroupMasterId = gm.MenuGroupMasterId
        AND d.MenuId = @NewMenuId
  );

COMMIT TRANSACTION;
GO

-- ভেরিফিকেশন
SELECT m.SL, m.MenuSL, m.ManuName, m.ControllerName, m.ActionName, m.ParantId, m.IsActive,
       gm.RoleId, d.CanView, d.CanAdd, d.CanEdit
FROM dbo.tblMainMenu m
LEFT JOIN dbo.tbl_MenuGroupDetail d ON d.MenuId = m.SL
LEFT JOIN dbo.tbl_MenuGroupMaster gm ON gm.MenuGroupMasterId = d.MenuGroupMasterId
WHERE m.ControllerName = 'POSalesAnalysisReport';
GO
