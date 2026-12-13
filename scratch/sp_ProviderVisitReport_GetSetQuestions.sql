USE [EPROGRAMDB_SMC]
GO

IF OBJECT_ID('dbo.sp_ProviderVisitReport_GetSetQuestions', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_ProviderVisitReport_GetSetQuestions
GO

CREATE PROCEDURE dbo.sp_ProviderVisitReport_GetSetQuestions
(
    @SetId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        SQ.SetId,
        SQ.SortOrder,
        QACol = 'QA' + CAST(SQ.SortOrder AS VARCHAR(10)),
        QB.QuestionTitle
    FROM dbo.tbl_CheckList_SetQuestion SQ WITH (NOLOCK)
    JOIN dbo.tbl_CheckList_QuestionBank QB WITH (NOLOCK) ON SQ.QuestionId = QB.QuestionId
    WHERE SQ.IsActive = 1
      AND (@SetId IS NULL OR SQ.SetId = @SetId)
    ORDER BY SQ.SetId, SQ.SortOrder;
END
GO
