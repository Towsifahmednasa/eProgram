using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IProviderDropoutReasonService
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse Save(ProviderDropoutReasonDao model, int currentUserId);
    }
}
