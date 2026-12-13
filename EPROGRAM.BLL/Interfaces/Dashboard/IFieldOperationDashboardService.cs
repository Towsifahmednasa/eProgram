using System;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Dashboard
{
    public interface IFieldOperationDashboardService
    {
        BaseResponse GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate);
        BaseResponse GetProgramDropdown();
        BaseResponse GetPoFoDropdown();
        BaseResponse GetProductTargetAchievement(int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, string? officerId, DateTime? fromDate, DateTime? toDate);
        BaseResponse GetRevenueTargetAchievement(int? financialYearId, DateTime? fromDate, DateTime? toDate);
        BaseResponse GetProductWiseOutletCoverage(int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, DateTime? fromDate, DateTime? toDate);
        BaseResponse GetCoveredNonCoveredProvider(int? programId, int? areaOfficeId, int? programOfficerId, DateTime? fromDate, DateTime? toDate, string? selectedProductKeys);
        BaseResponse GetProgramPOFOAreaWiseVisitedAndNonVisitedProvider(int? programId, int? areaOfficeId, DateTime? fromDate, DateTime? toDate);
        BaseResponse GetFcLarcVisitNonVisitAnalysis(DateTime? fromDate, DateTime? toDate);
        BaseResponse GetBasicRefresherTrainingCount(int? programId, DateTime? fromDate, DateTime? toDate);
        BaseResponse GetMaaSamabeshSummary(int? areaOfficeId, int? financialYearId, DateTime? fromDate, DateTime? toDate);
    }
}