using EPROGRAM.DAO.Entities.ProgramProductsSalesReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramProductsSalesReport
{
    public interface IProgramProductsSalesReport
    {
        BaseResponse GetReport(ProgramProductsSalesReportFilterDao filter);
        BaseResponse GetOffices();
        BaseResponse GetProducts();
    }
}
