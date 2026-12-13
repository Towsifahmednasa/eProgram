using EPROGRAM.DAO.Entities.ESalesInfo;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ESalesInfo
{
    public interface IESalesInfo
    {
        BaseResponse GetList(ESalesInfoListFilterDao filter);
    }
}
