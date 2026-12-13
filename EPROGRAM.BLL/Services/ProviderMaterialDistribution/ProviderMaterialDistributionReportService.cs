using EPROGRAM.BLL.Interfaces.ProviderMaterialDistribution;
using EPROGRAM.DAL.Interfaces.ProviderMaterialDistribution;
using EPROGRAM.DAO.Entities.ProviderMaterialDistribution;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.ProviderMaterialDistribution
{
    public class ProviderMaterialDistributionReportService : IProviderMaterialDistributionReportService
    {
        private readonly IProviderMaterialDistributionReportRepository _repo;

        public ProviderMaterialDistributionReportService(IProviderMaterialDistributionReportRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetDetailReport(ProviderMaterialDistributionReportFilterDao filter)
        {
            try
            {
                var data = _repo.GetDetailReport(filter);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider material distribution report.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetSummaryReport(ProviderMaterialDistributionSummaryReportFilterDao filter)
        {
            try
            {
                var data = _repo.GetSummaryReport(filter);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider material distribution summary report.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProviderDDL(int? areaOfficeId = null, int? fieldForceUserId = null)
        {
            try
            {
                var data = _repo.GetProviderDDL(areaOfficeId, fieldForceUserId);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load providers.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null)
        {
            try
            {
                var data = _repo.GetFieldForceDDL(areaOfficeId, loginUserId);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load field force users.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProductCategoryDDL()
        {
            try
            {
                var data = _repo.GetProductCategoryDDL();
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load product categories.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProductDDL()
        {
            try
            {
                var data = _repo.GetProductDDL();
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load products.", new List<string> { ex.Message });
            }
        }
    }
}
