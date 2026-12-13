using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Product
{
    public interface IProductCategory
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse Save(ProductCategoryDao model, int currentUserId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
