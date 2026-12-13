using EPROGRAM.DAO.Entities.EdmsReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.EdmsReport
{
    public interface IEdmsSummaryReport
    {
        BaseResponse GetDetailsReport(EdmsReportFilterDao filter, int? loginUserId = null);
        BaseResponse GetSummaryReport(EdmsReportFilterDao filter);
        BaseResponse GetProviderSummaryReport(EdmsReportFilterDao filter, int? loginUserId = null);
        BaseResponse GetDivisions();
        BaseResponse GetDistricts(string? division);
        BaseResponse GetThanas(string? district);
        BaseResponse GetPrograms();
        BaseResponse GetProgramOfficers();
    }
}
