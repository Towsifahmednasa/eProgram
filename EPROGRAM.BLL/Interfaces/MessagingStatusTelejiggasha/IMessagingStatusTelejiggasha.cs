using System.Collections.Generic;
using EPROGRAM.DAO.Entities.MessagingStatusTelejiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.MessagingStatusTelejiggasha
{
    public interface IMessagingStatusTelejiggasha
    {
        BaseResponse GetList();
        BaseResponse GetProgramShortNameLookup();
        BaseResponse GetTypeOfSMSLookup();
        BaseResponse GetMonthLookup();
        BaseResponse GetYearLookup();
        BaseResponse SaveExcelUpload(List<MessagingStatusTelejiggashaUploadRowDao> rows, int currentUserId);
        BaseResponse Update(MessagingStatusTelejiggashaUpdateRowDao row, int currentUserId);
    }
}
