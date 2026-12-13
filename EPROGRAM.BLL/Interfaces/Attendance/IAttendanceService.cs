using EPROGRAM.Shared.Responses;
using System;

namespace EPROGRAM.BLL.Interfaces.Attendance
{
    public interface IAttendanceService
    {
        BaseResponse GetAttendanceList(
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? loginUserId,
            int? programId = null);
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetUserDropdown(int? programId, int? areaOfficeId);
        BaseResponse GetApprovalStatusDropdown();
    }
}
