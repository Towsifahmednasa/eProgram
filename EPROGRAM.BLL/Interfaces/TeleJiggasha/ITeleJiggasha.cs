using System.Collections.Generic;
using EPROGRAM.DAO.Entities.TeleJiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.TeleJiggasha
{
    public interface ITeleJiggasha
    {
        BaseResponse GetList();
        BaseResponse SaveExcelUpload(List<TeleJiggashaUploadRowDao> rows, int currentUserId);
        BaseResponse GetGenderLookup();
        BaseResponse GetMaritalStatusLookup();
    }
}
