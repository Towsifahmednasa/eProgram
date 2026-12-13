using EPROGRAM.Shared.Responses;
using System;

namespace EPROGRAM.BLL.Interfaces.Dashboard
{
    public interface IMainDashboardService
    {
        BaseResponse GetProgramTabs(int loginUserId);
        BaseResponse GetDashboardData(int loginUserId, int? programId, DateTime? fromDate, DateTime? toDate, int? bspRegionalOfficeId = null, int? bspAreaOfficeId = null, int? bspDistrictId = null, int? bspThanaId = null);
        BaseResponse GetBlueStarBspCoverageRows(int? programId, DateTime? fromDate, DateTime? toDate, int? regionalOfficeId, int? areaOfficeId, int? districtId, int? thanaId);
        BaseResponse GetRoseStarActiveDistrictRows(int? programId, int? divisionId, DateTime? fromDate, DateTime? toDate);
        BaseResponse GetRoseStarPoFoVisitRows(int? programId, DateTime? fromDate, DateTime? toDate, int? areaOfficeId);
        BaseResponse GetGreenStarSalesVolumeRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId);
        BaseResponse GetBlueStarSalesRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId, string? programOfficerId, string? productCode);
        BaseResponse GetSalesRevenueRows(string starType, DateTime? fromDate, DateTime? toDate, int? areaOfficeId);
        BaseResponse GetPinkStarTrainingStatusRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId);
        BaseResponse GetGreenStarSignboardStatusDetails(string? status, DateTime? fromDate, DateTime? toDate, int? areaOfficeId, int? districtId, int? thanaId);
    }
}
