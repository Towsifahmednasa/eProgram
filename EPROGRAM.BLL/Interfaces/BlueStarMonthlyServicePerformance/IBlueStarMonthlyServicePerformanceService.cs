using System.Collections.Generic;
using EPROGRAM.DAO.Entities.BlueStarMonthlyServicePerformance;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.BlueStarMonthlyServicePerformance
{
    public interface IBlueStarMonthlyServicePerformanceService
    {
        BaseResponse GetList();
        BaseResponse GetProgramCodeLookup();
        BaseResponse SaveExcelUpload(List<BlueStarMonthlyServicePerformanceUploadRowDao> rows);
    }
}
