using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IProviderTransferService
    {
        BaseResponse GetUserLookup();
        BaseResponse GetProvidersByUser(int userId);
        BaseResponse TransferProviders(int fromUserId, int toUserId, IEnumerable<int> providerIds, int currentUserId);
    }
}
