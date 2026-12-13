using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Product
{
    public interface IProductType
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse Save(ProductTypeDao model, int currentUserId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
