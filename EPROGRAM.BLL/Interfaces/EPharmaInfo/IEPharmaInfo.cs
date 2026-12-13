using EPROGRAM.DAO.Entities.EPharmaInfo;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.EPharmaInfo
{
    public interface IEPharmaInfo
    {
        BaseResponse GetList(EPharmaInfoListFilterDao filter);
    }
}
