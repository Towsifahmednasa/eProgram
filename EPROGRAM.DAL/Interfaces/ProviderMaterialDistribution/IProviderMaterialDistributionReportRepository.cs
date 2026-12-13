using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.DAO.Entities.ProviderMaterialDistribution;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.DAO.Entities.StockIn;
using System.Collections.Generic;

namespace EPROGRAM.DAL.Interfaces.ProviderMaterialDistribution
{
    public interface IProviderMaterialDistributionReportRepository
    {
        List<ProviderMaterialDistributionReportDao> GetDetailReport(ProviderMaterialDistributionReportFilterDao filter);
        List<ProviderMaterialDistributionSummaryReportDao> GetSummaryReport(ProviderMaterialDistributionSummaryReportFilterDao filter);
        List<ProviderDDLDao> GetProviderDDL(int? areaOfficeId = null, int? fieldForceUserId = null);
        List<FieldForceUserDao> GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null);
        List<ProductCategoryDDLDao> GetProductCategoryDDL();
        List<ProductDDLDao> GetProductDDL();
    }
}
