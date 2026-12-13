using System.Collections.Generic;
using EPROGRAM.DAO.Entities.CallStatusPregnantWomen;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.CallStatusPregnantWomen
{
    public interface ICallStatusPregnantWomen
    {
        BaseResponse GetList();
        BaseResponse SaveExcelUpload(List<CallStatusPregnantWomenUploadRowDao> rows, int currentUserId);
        List<string> GetMonthLookup();
        List<string> GetYearLookup();
    }
}
