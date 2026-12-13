using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Provider
{
    /// <summary>
    /// Business service for the Provider Report Summary module.
    /// </summary>
    public class ProviderReportSummaryService : IProviderReportSummaryService
    {
        private readonly ProviderReportSummaryRepository _repo;

        public ProviderReportSummaryService(ProviderReportSummaryRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null)
        {
            try
            {
                var (rows, total) = _repo.GetList(
                    programId,
                    thanaId,
                    districtId,
                    divisionId,
                    fromDate,
                    toDate,
                    isActive,
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    loginUserId,
                    pageNo,
                    pageSize,
                    isExport,
                    searchText
                );

                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider summary report.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramProviderReportDDL()
        {
            try
            {
                return Response.Ok(_repo.GetProgramProviderReportDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load report programs.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetUserProviderReportDDL()
        {
            try
            {
                return Response.Ok(_repo.GetUserProviderReportDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load report users.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPermittedDropdowns(int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetPermittedDropdowns(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load permitted filters.", new List<string> { ex.Message });
            }
        }
    }
}

