using EPROGRAM.DAO.Entities.POSalesAnalysisReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.POSalesAnalysisReport
{
    public interface IPOSalesAnalysisReportService
    {
        BaseResponse GetFilterDropdowns();
        BaseResponse GetReport(POSalesAnalysisReportFilterDao filter);
    }
}
