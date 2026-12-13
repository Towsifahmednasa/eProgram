using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.FullcareSalesReport;
using EPROGRAM.DAL.Repositories.FullcareSalesReport;
using EPROGRAM.DAO.Entities.FullcareSalesReport;

namespace EPROGRAM.BLL.Services.FullcareSalesReport
{
    public class FullcareSalesReportService : IFullcareSalesReport
    {
        private readonly FullcareSalesReportRepository _repository;

        public FullcareSalesReportService()
        {
            _repository = new FullcareSalesReportRepository();
        }

        public FullcareSalesReportService(FullcareSalesReportRepository repository)
        {
            _repository = repository ?? new FullcareSalesReportRepository();
        }

        public FullcareSalesReportResultDto GetReportData(FullcareSalesReportFilterDao filter)
        {
            return _repository.GetReportData(filter);
        }

        public List<string> GetProducts()
        {
            return _repository.GetProducts();
        }
    }
}
