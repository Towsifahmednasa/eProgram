using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.TourPlan;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.TourPlan;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.TourPlan;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.TourPlan
{
    public class TourPlanService : ITourPlanService
    {
        private readonly TourPlanRepository _repo;
        private readonly AuthUserRepository _userRepo;

        public TourPlanService(TourPlanRepository repo, AuthUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
        }

        public BaseResponse GetList(int? planYear, int? planMonth, int? userId, int? userRoleId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, int? programId, int? divisionId, int? districtId, int? thanaId, string? approvalStatus)
        {
            try
            {
                List<TourPlanListDao> rows = _repo.GetList(planYear, planMonth, userId, userRoleId, divisionalOfficeId, regionalOfficeId, areaOfficeId, programId, divisionId, districtId, thanaId, approvalStatus);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load tour plan list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                var rows = _repo.GetProgramDDL(loginUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetEmployeeLookup()
        {
            try
            {
                List<AuthUserDao> rows = _userRepo.GetEmployeeDropdown();
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load employees.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetRoleLookup()
        {
            try
            {
                List<AuthRoleDao> rows = _repo.GetRoleLookup();
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user roles.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetApprovalStatusLookup()
        {
            try
            {
                List<string> rows = _repo.GetApprovalStatusLookup();
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load approval statuses.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetDetails(int tourPlanId)
        {
            try
            {
                List<TourPlanDetailDao> rows = _repo.GetDetails(tourPlanId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load tour plan details.", new List<string> { ex.Message });
            }
        }
    }
}
