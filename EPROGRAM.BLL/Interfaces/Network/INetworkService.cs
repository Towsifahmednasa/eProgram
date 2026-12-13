using EPROGRAM.DAO.Entities.Network;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Network
{
    public interface INetworkService
    {
        BaseResponse GetAll();
        BaseResponse GetByIdWithPrograms(int networkId);
        BaseResponse SaveWithPrograms(NetworkDao model, int currentUserId);
        BaseResponse Delete(int networkId, int currentUserId);
    }
}
