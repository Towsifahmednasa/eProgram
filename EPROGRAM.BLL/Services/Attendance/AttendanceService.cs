using EPROGRAM.BLL.Interfaces.Attendance;
using EPROGRAM.DAL.Repositories.Attendance;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.Attendance
{
    public class AttendanceService : IAttendanceService
    {
        private readonly AttendanceRepository _attendanceRepo;
        private readonly AuthUserRepository _userRepo;

        public AttendanceService(AttendanceRepository attendanceRepo, AuthUserRepository userRepo)
        {
            _attendanceRepo = attendanceRepo;
            _userRepo = userRepo;
        }

        public BaseResponse GetAttendanceList(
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
            int? programId = null)
        {
            try
            {
                var list = _attendanceRepo.GetAttendanceList(
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    fromDate,
                    toDate,
                    divisionId,
                    districtId,
                    thanaId,
                    loginUserId,
                    programId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load attendance list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetUserDropdown(int? programId, int? areaOfficeId)
        {
            try
            {
                var users = _attendanceRepo.GetProgramWiseUserDropdown(programId, areaOfficeId);
                return Response.Ok(users);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                var programs = _attendanceRepo.GetProgramDDL(loginUserId);
                return Response.Ok(programs);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetApprovalStatusDropdown()
        {
            try
            {
                var list = _attendanceRepo.GetApprovalStatuses();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load approval statuses.", new List<string> { ex.Message });
            }
        }
    }
}
