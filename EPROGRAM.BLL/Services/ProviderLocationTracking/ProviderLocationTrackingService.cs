using EPROGRAM.BLL.Interfaces.ProviderLocationTracking;
using EPROGRAM.DAL.Repositories.ProviderLocationTracking;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.ProviderLocationTracking
{
    public class ProviderLocationTrackingService : IProviderLocationTrackingService
    {
        private readonly IProviderLocationTrackingRepository _repo;

        public ProviderLocationTrackingService()
        {
            _repo = new ProviderLocationTrackingRepository();
        }

        public ProviderLocationTrackingService(IProviderLocationTrackingRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetTracking(string programIds)
        {
            try
            {
                var list = _repo.GetTracking(programIds);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider location tracking.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL()
        {
            try
            {
                var list = _repo.GetProgramDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program dropdown.", new List<string> { ex.Message });
            }
        }
    }
}
