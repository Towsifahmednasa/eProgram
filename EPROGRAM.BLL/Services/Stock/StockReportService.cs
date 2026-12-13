using EPROGRAM.BLL.Interfaces.Stock;
using EPROGRAM.DAL.Repositories.Stock;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.Stock
{
    public class StockReportService : IStockReport
    {
        private readonly StockReportRepository _repo;

        public StockReportService(StockReportRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetCurrentStockReport(CurrentStockReportFilterDao filter)
        {
            try
            {
                var data = _repo.GetCurrentStockReport(filter);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load current stock report.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetCurrentStockSummaryReport(CurrentStockSummaryReportFilterDao filter)
        {
            try
            {
                var data = _repo.GetCurrentStockSummaryReport(filter);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load current stock summary report.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPoFoAllocationReport(PoFoAllocationReportFilterDao filter)
        {
            try
            {
                var data = _repo.GetPoFoAllocationReport(filter);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load PO / FO allocation report.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPoFoAllocationSummaryReport(PoFoAllocationSummaryReportFilterDao filter)
        {
            try
            {
                var data = _repo.GetPoFoAllocationSummaryReport(filter);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load PO / FO allocation summary report.", new List<string> { ex.Message });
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

        public BaseResponse GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null)
        {
            try
            {
                var data = _repo.GetFieldForceDDL(areaOfficeId, loginUserId);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load field force.", new List<string> { ex.Message });
            }
        }
    }
}
