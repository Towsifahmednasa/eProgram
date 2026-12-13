using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Provider
{
    public class ProviderWiseRevenueService : IProviderWiseRevenueService
    {
        private readonly ProviderWiseRevenueRepository _repository;

        public ProviderWiseRevenueService(ProviderWiseRevenueRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetList(
            int? userId,
            int? programId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            try
            {
                var rows = _repository.GetList(
                    userId,
                    programId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    fromDate,
                    toDate);

                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = rows.Count
                });
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load provider wise revenue.",
                    new List<string> { ex.Message });
            }
        }
    }
}
