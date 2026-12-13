using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Stock
{
    public interface IStockAllocation
    {
        BaseResponse GetAll();
        BaseResponse GetByIdWithDetails(int materialAssignMasterId);

        BaseResponse GetAreaOfficeDDL();
        BaseResponse GetFieldForceDDL();
        BaseResponse GetAreaOfficeProducts(int areaOfficeId);
        BaseResponse GetProductDDL(); // Product dropdown for allocations
        BaseResponse SaveWithDetails(StockAllocationDao model, int currentUserId);
        BaseResponse Delete(int materialAssignMasterId, int currentUserId);
    }
}
