using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.DAL.Repositories.Dashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Dashboard
{
    public class TeleJiggashaDashboardService : ITeleJiggashaDashboardService
    {
        private readonly TeleJiggashaDashboardRepository _repository;

        public TeleJiggashaDashboardService(TeleJiggashaDashboardRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetDashboardData(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var data = _repository.GetDashboardData(fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load TeleJiggasha dashboard data.", new List<string> { ex.Message });
            }
        }
    }
}
