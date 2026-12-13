using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.TourPlan
{
    public interface ITourPlanService
    {
        BaseResponse GetList(int? planYear, int? planMonth, int? userId, int? userRoleId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, int? programId, int? divisionId, int? districtId, int? thanaId, string? approvalStatus);
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetEmployeeLookup();
        BaseResponse GetRoleLookup();
        BaseResponse GetApprovalStatusLookup();
        BaseResponse GetDetails(int tourPlanId);
    }
}
