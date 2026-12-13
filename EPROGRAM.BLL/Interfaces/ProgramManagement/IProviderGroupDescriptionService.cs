using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramManagement
{
    public interface IProviderGroupDescriptionService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int id);
        BaseResponse Save(ProviderGroupDescriptionDao model, int currentUserId);
    }
}


