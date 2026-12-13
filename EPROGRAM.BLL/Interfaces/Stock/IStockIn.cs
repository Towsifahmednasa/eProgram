using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.StockIn
{
    public interface IStockIn
    {
        BaseResponse GetAll();
        BaseResponse GetByIdWithDetails(int stockMasterId);

        BaseResponse GetAreaOfficeDDL();
        BaseResponse GetProductDDL();

        BaseResponse SaveWithDetails(StockInDao model, int currentUserId);
        BaseResponse SaveProductWiseAllocation(ProductWiseStockInDao model, int currentUserId);
        BaseResponse Delete(int stockMasterId, int currentUserId);
    }
}
