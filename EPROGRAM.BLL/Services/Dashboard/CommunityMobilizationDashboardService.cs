using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.DAL.Interfaces.Dashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Dashboard
{
    public class CommunityMobilizationDashboardService : ICommunityMobilizationDashboardService
    {
        private readonly ICommunityMobilizationDashboardRepository _repository;

        public CommunityMobilizationDashboardService(ICommunityMobilizationDashboardRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var data = _repository.GetDashboardData(programId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load community mobilization dashboard data.", new List<string> { ex.Message });
            }
        }
    }
}
