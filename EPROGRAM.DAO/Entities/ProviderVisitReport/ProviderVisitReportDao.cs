using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ProviderVisitReport
{
    public class ProviderVisitReportRowDao
    {
        public int TotalCount { get; set; }
        public int SL { get; set; }
        public int SubmissionId { get; set; }
        public string VisitedDate { get; set; } = string.Empty;
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public string SetName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;

        // QA Columns (QA1 to QA40)
        public string? QA1 { get; set; }
        public string? QA2 { get; set; }
        public string? QA3 { get; set; }
        public string? QA4 { get; set; }
        public string? QA5 { get; set; }
        public string? QA6 { get; set; }
        public string? QA7 { get; set; }
        public string? QA8 { get; set; }
        public string? QA9 { get; set; }
        public string? QA10 { get; set; }
        public string? QA11 { get; set; }
        public string? QA12 { get; set; }
        public string? QA13 { get; set; }
        public string? QA14 { get; set; }
        public string? QA15 { get; set; }
        public string? QA16 { get; set; }
        public string? QA17 { get; set; }
        public string? QA18 { get; set; }
        public string? QA19 { get; set; }
        public string? QA20 { get; set; }
        public string? QA21 { get; set; }
        public string? QA22 { get; set; }
        public string? QA23 { get; set; }
        public string? QA24 { get; set; }
        public string? QA25 { get; set; }
        public string? QA26 { get; set; }
        public string? QA27 { get; set; }
        public string? QA28 { get; set; }
        public string? QA29 { get; set; }
        public string? QA30 { get; set; }
        public string? QA31 { get; set; }
        public string? QA32 { get; set; }
        public string? QA33 { get; set; }
        public string? QA34 { get; set; }
        public string? QA35 { get; set; }
        public string? QA36 { get; set; }
        public string? QA37 { get; set; }
        public string? QA38 { get; set; }
        public string? QA39 { get; set; }
        public string? QA40 { get; set; }
    }

    public class ProviderVisitReportFilterDao
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string VisitType { get; set; } = "AllVisit"; // AllVisit or UniqueVisit
        public int? ProgramId { get; set; }
        public int? SetId { get; set; }
        public int? DivisionalOfficeId { get; set; }
        public int? RegionalOfficeId { get; set; }
        public int? AreaOfficeId { get; set; }
        public int? DivisionId { get; set; }
        public int? DistrictId { get; set; }
        public int? ThanaId { get; set; }
        public int? UserId { get; set; }
        public string? SearchText { get; set; }
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool IsExport { get; set; } = false;
    }

    public class ProviderVisitSetQuestionDao
    {
        public int SetId { get; set; }
        public int SortOrder { get; set; }
        public string QACol { get; set; } = string.Empty;
        public string QuestionTitle { get; set; } = string.Empty;
    }
}
