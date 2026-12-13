using System;
using EPROGRAM.BLL.Interfaces.GoldStarReport;
using EPROGRAM.DAL.Repositories.GoldStarReport;
using EPROGRAM.DAO.Entities.GoldStarReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.GoldStarReport
{
    public class GoldStarReportService : IGoldStarReportService
    {
        private static readonly int[] AllowedPageSizes = { 10, 20, 50, 100 };
        private readonly GoldStarReportRepository _repository;

        public GoldStarReportService(GoldStarReportRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetFilterDropdowns()
        {
            try
            {
                var data = _repository.GetFilterDropdowns();
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Error loading Gold Star Report filters: " + ex.Message);
            }
        }

        public BaseResponse GetReport(GoldStarReportFilterDao filter)
        {
            filter ??= new GoldStarReportFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;
            filter.Division = (filter.Division ?? string.Empty).Trim();
            filter.District = (filter.District ?? string.Empty).Trim();
            filter.Thana = (filter.Thana ?? string.Empty).Trim();
            filter.Office = (filter.Office ?? string.Empty).Trim();
            filter.ProgramName = (filter.ProgramName ?? string.Empty).Trim();
            filter.ProgramOfficerId = (filter.ProgramOfficerId ?? string.Empty).Trim();
            filter.ProductList = (filter.ProductList ?? string.Empty).Trim();
            filter.SalesType = string.IsNullOrWhiteSpace(filter.SalesType) ? "All" : filter.SalesType.Trim();
            filter.ReportType = string.Equals(filter.ReportType?.Trim(), "Details", StringComparison.OrdinalIgnoreCase) ? "Details" : "Summary";
            filter.SearchText = (filter.SearchText ?? string.Empty).Trim();
            filter.PageNumber = Math.Max(1, filter.PageNumber);

            if (!filter.IsExport)
            {
                filter.PageSize = Array.IndexOf(AllowedPageSizes, filter.PageSize) >= 0 ? filter.PageSize : 10;
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
                return Response.Fail("From Date cannot be greater than To Date.");

            try
            {
                var result = _repository.GetReportData(filter);
                return Response.Ok(result);
            }
            catch (Exception ex)
            {
                return Response.Fail("Error loading Gold Star Report: " + ex.Message);
            }
        }
    }
}
