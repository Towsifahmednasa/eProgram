using EPROGRAM.BLL.Interfaces.ChecklistWiseUserTracking;
using EPROGRAM.DAL.Repositories.ChecklistWiseUserTracking;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.ChecklistWiseUserTracking
{
    public class ChecklistWiseUserTrackingService : IChecklistWiseUserTrackingService
    {
        private readonly ChecklistWiseUserTrackingRepository _repo;

        public ChecklistWiseUserTrackingService(ChecklistWiseUserTrackingRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetTracking(int userId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var list = _repo.GetTracking(userId, fromDate, toDate);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist-wise user tracking.", new List<string> { ex.Message });
            }
        }
    }
}
