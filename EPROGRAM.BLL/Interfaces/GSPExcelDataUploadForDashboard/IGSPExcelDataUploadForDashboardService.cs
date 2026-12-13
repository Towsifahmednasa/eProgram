using System.Collections.Generic;
using EPROGRAM.DAO.Entities.GSPExcelDataUploadForDashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.GSPExcelDataUploadForDashboard
{
    public interface IGSPExcelDataUploadForDashboardService
    {
        BaseResponse GetList();
        BaseResponse SaveExcelUpload(List<GSPExcelDataUploadForDashboardUploadRowDao> rows, int? entryBy);
    }
}
