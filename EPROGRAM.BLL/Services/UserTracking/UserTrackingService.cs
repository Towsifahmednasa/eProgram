using EPROGRAM.BLL.Interfaces.UserTracking;
using EPROGRAM.DAL.Repositories.UserTracking;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.UserTracking
{
    public class UserTrackingService : IUserTrackingService
    {
        private readonly UserTrackingRepository _repo;

        public UserTrackingService(UserTrackingRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetTracking(int userId, DateTime trackDate)
        {
            try
            {
                var list = _repo.GetTracking(userId, trackDate);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user tracking.", new List<string> { ex.Message });
            }
        }
    }
}
