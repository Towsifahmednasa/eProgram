using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.DAL.Repositories.Dashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Dashboard
{
    public class FieldForceDashboardService : IFieldForceDashboardService
    {
        private readonly FieldForceDashboardRepository _repository;

        public FieldForceDashboardService(FieldForceDashboardRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetProviderVisitCounts()
        {
            try
            {
                var rows = _repository.GetProviderVisitCounts();
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load field force dashboard data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetTeleJiggashaDashboardData()
        {
            try
            {
                var data = _repository.GetTeleJiggashaDashboardData();
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load TeleJiggasha dashboard data.", new List<string> { ex.Message });
            }
        }
    }
}
