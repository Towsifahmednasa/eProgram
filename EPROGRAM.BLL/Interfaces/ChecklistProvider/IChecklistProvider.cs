using EPROGRAM.Shared.Responses;
using EPROGRAM.DAO.Entities.ChecklistProvider;

namespace EPROGRAM.BLL.Interfaces.ChecklistProvider
{
    public interface IChecklistProvider
    {
        BaseResponse GetProviderList(int userId);
        BaseResponse GetSubmissionScreenData(int providerId, int userId);
        BaseResponse SaveSubmission(ChecklistProviderSubmissionSaveDao model, int userId);
    }
}
