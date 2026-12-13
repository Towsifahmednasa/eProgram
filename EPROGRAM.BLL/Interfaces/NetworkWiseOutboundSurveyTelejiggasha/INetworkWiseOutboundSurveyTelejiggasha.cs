using System.Collections.Generic;
using EPROGRAM.DAO.Entities.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.NetworkWiseOutboundSurveyTelejiggasha
{
    public interface INetworkWiseOutboundSurveyTelejiggasha
    {
        BaseResponse GetList();
        BaseResponse SaveExcelUpload(List<NetworkWiseOutboundSurveyTelejiggashaUploadRowDao> rows, int currentUserId);
        BaseResponse Update(NetworkWiseOutboundSurveyTelejiggashaListRowDao model, int currentUserId);
        BaseResponse GetNetworkLookup();
        BaseResponse GetMonthLookup();
        BaseResponse GetYearLookup();
    }
}
