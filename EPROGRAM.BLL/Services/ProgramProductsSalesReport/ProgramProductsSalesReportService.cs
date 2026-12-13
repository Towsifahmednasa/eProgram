using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ProgramProductsSalesReport;
using EPROGRAM.DAL.Repositories.ProgramProductsSalesReport;
using EPROGRAM.DAO.Entities.ProgramProductsSalesReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProgramProductsSalesReport
{
    public class ProgramProductsSalesReportService : IProgramProductsSalesReport
    {
        private static readonly int[] AllowedPageSizes = { 10, 20, 50, 100 };
        private readonly ProgramProductsSalesReportRepository _repository;

        public ProgramProductsSalesReportService(ProgramProductsSalesReportRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetReport(ProgramProductsSalesReportFilterDao filter)
        {
            filter ??= new ProgramProductsSalesReportFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;
            filter.Office = (filter.Office ?? string.Empty).Trim();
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
                return Response.Fail("Error loading Program Products Sales Report: " + ex.Message);
            }
        }

        public BaseResponse GetOffices()
        {
            try
            {
                var list = _repository.GetOffices();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Error loading offices: " + ex.Message);
            }
        }

        public BaseResponse GetProducts()
        {
            try
            {
                var list = _repository.GetProducts();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Error loading products: " + ex.Message);
            }
        }
    }
}
