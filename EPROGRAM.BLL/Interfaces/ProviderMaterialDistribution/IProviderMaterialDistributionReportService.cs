using EPROGRAM.DAO.Entities.ProviderMaterialDistribution;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProviderMaterialDistribution
{
    public interface IProviderMaterialDistributionReportService
    {
        BaseResponse GetDetailReport(ProviderMaterialDistributionReportFilterDao filter);
        BaseResponse GetSummaryReport(ProviderMaterialDistributionSummaryReportFilterDao filter);
        BaseResponse GetProviderDDL(int? areaOfficeId = null, int? fieldForceUserId = null);
        BaseResponse GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null);
        BaseResponse GetProductCategoryDDL();
        BaseResponse GetProductDDL();
    }
}
