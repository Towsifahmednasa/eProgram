using System;
using EPROGRAM.BLL.Interfaces.POSalesAnalysisReport;
using EPROGRAM.DAL.Repositories.POSalesAnalysisReport;
using EPROGRAM.DAO.Entities.POSalesAnalysisReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.POSalesAnalysisReport
{
    public class POSalesAnalysisReportService : IPOSalesAnalysisReportService
    {
        private static readonly int[] AllowedPageSizes = { 10, 20, 50, 100 };
        private readonly POSalesAnalysisReportRepository _repository;

        public POSalesAnalysisReportService(POSalesAnalysisReportRepository repository)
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
                return Response.Fail("Error loading PO Sales Analysis Report filters: " + ex.Message);
            }
        }

        public BaseResponse GetReport(POSalesAnalysisReportFilterDao filter)
        {
            filter ??= new POSalesAnalysisReportFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;

            string rowBy = (filter.RowBy ?? string.Empty).Trim();
            filter.RowBy = rowBy switch
            {
                "Month" => "Month",
                "District" => "District",
                "Thana" => "Thana",
                _ => "Area"
            };

            filter.ColumnBy = string.Equals(filter.ColumnBy?.Trim(), "National", StringComparison.OrdinalIgnoreCase) ? "National" : "Product";
            filter.UnitType = string.Equals(filter.UnitType?.Trim(), "BaseUnit", StringComparison.OrdinalIgnoreCase) ? "BaseUnit" : "SalesUnit";
            filter.OfficeList = (filter.OfficeList ?? string.Empty).Trim();
            filter.POGroups = (filter.POGroups ?? string.Empty).Trim();
            filter.ProductList = (filter.ProductList ?? string.Empty).Trim();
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
                return Response.Fail("Error loading PO Sales Analysis Report: " + ex.Message);
            }
        }
    }
}
