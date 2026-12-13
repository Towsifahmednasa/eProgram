using System;
using EPROGRAM.BLL.Interfaces.EPharmaInfo;
using EPROGRAM.DAL.Repositories.EPharmaInfo;
using EPROGRAM.DAO.Entities.EPharmaInfo;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.EPharmaInfo
{
    public class EPharmaInfoService : IEPharmaInfo
    {
        private static readonly int[] AllowedPageSizes = { 10, 25, 50, 100 };
        private readonly EPharmaInfoRepository _repository;

        public EPharmaInfoService(EPharmaInfoRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetList(EPharmaInfoListFilterDao filter)
        {
            filter ??= new EPharmaInfoListFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;
            filter.SearchText = (filter.SearchText ?? string.Empty).Trim();
            filter.PageNumber = Math.Max(1, filter.PageNumber);
            filter.PageSize = Array.IndexOf(AllowedPageSizes, filter.PageSize) >= 0 ? filter.PageSize : 10;

            if (filter.PageNumber > 1000000)
                return Response.Fail("Page number is outside the allowed range.");

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
                return Response.Fail("From Date cannot be greater than To Date.");

            if (filter.SearchText.Length > 100)
                return Response.Fail("Search text cannot exceed 100 characters.");

            try
            {
                var (rows, total) = _repository.GetList(filter);
                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total,
                    filter.PageNumber,
                    filter.PageSize
                });
            }
            catch
            {
                return Response.Fail("Failed to load E-Pharma sales information.");
            }
        }
    }
}
