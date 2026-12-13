using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.StockIn
{
    public interface IStockInApprovalService
    {
        BaseResponse GetPendingList(int? status);
        BaseResponse GetDetails(int stockMasterId);
        BaseResponse ProcessAction(int stockMasterId, int userId, string action, string? remarks);
    }
}
