using System.Collections.Generic;
using EPROGRAM.DAO.Entities.ProviderVisitReport;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.ChecklistResponse;
using EPROGRAM.DAO.Entities.Auth;

namespace EPROGRAM.DAL.Interfaces.ProviderVisitReport
{
    public interface IProviderVisitReportRepository
    {
        List<Dictionary<string, object?>> GetReportList(ProviderVisitReportFilterDao filter, int? loginUserId);
        List<ProviderVisitSetQuestionDao> GetSetQuestions(int? setId);
        List<ProgramDDLDao> GetPrograms();
        List<ChecklistSetDDLDao> GetSets(int? programId);
        List<AuthUserDao> GetUsers(int? programId, int? areaOfficeId, int? loginUserId);
    }
}
