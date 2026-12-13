using System.Collections.Generic;
using EPROGRAM.DAO.Entities.CounselingAreaTelejiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.CounselingAreaTelejiggasha
{
    public interface ICounselingAreaTelejiggasha
    {
        BaseResponse GetList();
        BaseResponse GetCounselingAreaLookup();
        BaseResponse GetMonthLookup();
        BaseResponse GetYearLookup();
        BaseResponse SaveExcelUpload(List<CounselingAreaTelejiggashaUploadRowDao> rows, int currentUserId);
        BaseResponse Update(CounselingAreaTelejiggashaUpdateRowDao row, int currentUserId);
    }
}
