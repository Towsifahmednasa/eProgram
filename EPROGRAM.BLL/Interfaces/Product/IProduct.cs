using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Product
{
    public interface IProduct
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse Save(ProductDao model, int currentUserId);
        BaseResponse Delete(int id);

        // DDL
        BaseResponse GetAllUOM();
        BaseResponse GetAllProductCategory();
        BaseResponse GetAllProductType();
    }
}
