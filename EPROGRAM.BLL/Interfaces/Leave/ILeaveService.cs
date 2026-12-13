using EPROGRAM.Shared.Responses;
using System;

namespace EPROGRAM.BLL.Interfaces.Leave
{
    public interface ILeaveService
    {
        BaseResponse GetLeaveList(int? userId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, int? programId, int? divisionId, int? districtId, int? thanaId, DateTime? fromDate, DateTime? toDate, string? approvalStatus);
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetUserDropdown(int? programId, int? areaOfficeId);
    }
}
