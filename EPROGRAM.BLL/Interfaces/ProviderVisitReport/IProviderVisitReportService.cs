using System.Collections.Generic;
using EPROGRAM.DAO.Entities.ProviderVisitReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProviderVisitReport
{
    public interface IProviderVisitReportService
    {
        BaseResponse GetReportList(ProviderVisitReportFilterDao filter, int? loginUserId);
        BaseResponse GetSetQuestions(int? setId);
        BaseResponse GetPrograms();
        BaseResponse GetSets(int? programId);
        BaseResponse GetUsers(int? programId, int? areaOfficeId, int? loginUserId);
    }
}
