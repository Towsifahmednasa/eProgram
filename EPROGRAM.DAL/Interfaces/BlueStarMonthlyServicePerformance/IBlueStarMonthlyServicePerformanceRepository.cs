using System.Collections.Generic;
using EPROGRAM.DAO.Entities.BlueStarMonthlyServicePerformance;

namespace EPROGRAM.DAL.Interfaces.BlueStarMonthlyServicePerformance
{
    public interface IBlueStarMonthlyServicePerformanceRepository
    {
        (List<BlueStarMonthlyServicePerformanceListRowDao> Rows, int Total) GetList();
        List<string> GetProgramCodeLookup();
        bool SaveExcelUpload(List<BlueStarMonthlyServicePerformanceUploadRowDao> rows, out int insertedCount);
    }
}
