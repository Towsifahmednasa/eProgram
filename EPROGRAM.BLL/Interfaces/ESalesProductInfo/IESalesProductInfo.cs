using EPROGRAM.DAO.Entities.ESalesProductInfo;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ESalesProductInfo
{
    public interface IESalesProductInfo
    {
        BaseResponse GetList(ESalesProductInfoListFilterDao filter);
        BaseResponse GetById(int id);
        BaseResponse Update(ESalesProductInfoUpdateDao model);
    }
}
