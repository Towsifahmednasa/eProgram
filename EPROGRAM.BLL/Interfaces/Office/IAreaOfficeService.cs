using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Office
{
    public interface IAreaOfficeService
    {
        BaseResponse GetAll();
        BaseResponse GetById(int areaOfficeId);
        BaseResponse GetByRegional(int regionalOfficeId);
        BaseResponse Save(AreaOfficeDao model, int currentUserId);
        BaseResponse Delete(int areaOfficeId, int currentUserId);
    }
}
