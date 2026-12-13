using System.Collections.Generic;
using EPROGRAM.DAO.Entities.GSPExcelDataUploadForDashboard;

namespace EPROGRAM.DAL.Interfaces.GSPExcelDataUploadForDashboard
{
    public interface IGSPExcelDataUploadForDashboardRepository
    {
        (List<GSPExcelDataUploadForDashboardListRowDao> Rows, int Total) GetList();
        bool SaveExcelUpload(List<GSPExcelDataUploadForDashboardSaveRowDao> rows, int? entryBy, out int insertedCount);
    }
}
