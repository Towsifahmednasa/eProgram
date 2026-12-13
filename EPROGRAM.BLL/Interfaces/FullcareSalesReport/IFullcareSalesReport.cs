using System.Collections.Generic;
using EPROGRAM.DAO.Entities.FullcareSalesReport;

namespace EPROGRAM.BLL.Interfaces.FullcareSalesReport
{
    public interface IFullcareSalesReport
    {
        FullcareSalesReportResultDto GetReportData(FullcareSalesReportFilterDao filter);
        List<string> GetProducts();
    }
}
