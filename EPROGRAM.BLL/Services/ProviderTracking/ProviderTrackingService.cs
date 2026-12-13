using EPROGRAM.BLL.Interfaces.ProviderTracking;
using EPROGRAM.DAL.Repositories.ProviderTracking;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.ProviderTracking
{
    public class ProviderTrackingService : IProviderTrackingService
    {
        private readonly ProviderTrackingRepository _repo;

        public ProviderTrackingService(ProviderTrackingRepository repo)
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
                return Response.Fail("Failed to load provider tracking.", new List<string> { ex.Message });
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
