using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Stock
{
    public interface IStockPoFoWiseAllocation
    {
        BaseResponse GetAll();
        BaseResponse GetByIdWithDetails(int poFoAssignMasterId);
        BaseResponse GetAreaOfficeDDL();
        BaseResponse GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null);
        BaseResponse GetAreaOfficeProductsWithCurrentStock(int areaOfficeId, int poFoAssignMasterId = 0);
        BaseResponse SaveWithDetails(StockPoFoWiseAllocationDao model, int currentUserId);
        BaseResponse Delete(int poFoAssignMasterId, int currentUserId);
    }
}
