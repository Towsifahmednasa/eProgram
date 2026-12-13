using EPROGRAM.BLL.Interfaces.Leave;
using EPROGRAM.DAL.Repositories.Leave;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.Leave
{
    public class LeaveService : ILeaveService
    {
        private readonly LeaveRepository _repo;

        public LeaveService(LeaveRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetLeaveList(int? userId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, int? programId, int? divisionId, int? districtId, int? thanaId, DateTime? fromDate, DateTime? toDate, string? approvalStatus)
        {
            try
            {
                var list = _repo.GetLeaveList(userId, divisionalOfficeId, regionalOfficeId, areaOfficeId, programId, divisionId, districtId, thanaId, fromDate, toDate, approvalStatus);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load leave list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                var list = _repo.GetProgramDDL(loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetUserDropdown(int? programId, int? areaOfficeId)
        {
            try
            {
                var list = _repo.GetProgramWiseUserDropdown(programId, areaOfficeId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.", new List<string> { ex.Message });
            }
        }
    }
}
