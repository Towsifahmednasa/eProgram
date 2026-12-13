using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Stock
{
    public interface IStockReport
    {
        BaseResponse GetCurrentStockReport(CurrentStockReportFilterDao filter);
        BaseResponse GetCurrentStockSummaryReport(CurrentStockSummaryReportFilterDao filter);
        BaseResponse GetPoFoAllocationReport(PoFoAllocationReportFilterDao filter);
        BaseResponse GetPoFoAllocationSummaryReport(PoFoAllocationSummaryReportFilterDao filter);
        BaseResponse GetProductCategoryDDL();
        BaseResponse GetProductDDL();
        BaseResponse GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null);
    }
}
