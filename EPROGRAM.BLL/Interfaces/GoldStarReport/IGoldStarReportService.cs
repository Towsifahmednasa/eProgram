using EPROGRAM.DAO.Entities.GoldStarReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.GoldStarReport
{
    public interface IGoldStarReportService
    {
        BaseResponse GetFilterDropdowns();
        BaseResponse GetReport(GoldStarReportFilterDao filter);
    }
}
