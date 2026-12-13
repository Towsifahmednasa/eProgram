using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.DAL.Interfaces.Dashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Dashboard
{
    public class MarketingDashboardService : IMarketingDashboardService
    {
        private readonly IMarketingDashboardRepository _repository;

        public MarketingDashboardService(IMarketingDashboardRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetDashboardData(string? productCode, DateTime? dateFrom, DateTime? dateTo, string? salesTargetUnitMode)
        {
            try
            {
                var data = _repository.GetDashboardData(productCode, dateFrom, dateTo, salesTargetUnitMode);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load marketing dashboard data.", new List<string> { ex.Message });
            }
        }
    }
}
