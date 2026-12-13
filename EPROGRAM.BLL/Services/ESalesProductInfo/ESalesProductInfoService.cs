using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ESalesProductInfo;
using EPROGRAM.DAL.Repositories.ESalesProductInfo;
using EPROGRAM.DAO.Entities.ESalesProductInfo;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ESalesProductInfo
{
    public class ESalesProductInfoService : IESalesProductInfo
    {
        private static readonly int[] AllowedPageSizes = { 10, 20, 50 };
        private readonly ESalesProductInfoRepository _repository;

        public ESalesProductInfoService(ESalesProductInfoRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetList(ESalesProductInfoListFilterDao filter)
        {
            filter ??= new ESalesProductInfoListFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;
            filter.SearchText = (filter.SearchText ?? string.Empty).Trim();
            filter.PageNumber = Math.Max(1, filter.PageNumber);
            filter.PageSize = Array.IndexOf(AllowedPageSizes, filter.PageSize) >= 0 ? filter.PageSize : 10;

            if (filter.PageNumber > 1000000)
                return Response.Fail("Page number is outside the allowed range.");

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
                return Response.Fail("From Date cannot be greater than To Date.");

            if (filter.SearchText.Length > 100)
                return Response.Fail("Search text cannot exceed 100 characters.");

            try
            {
                var (rows, total) = _repository.GetList(filter);
                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total,
                    filter.PageNumber,
                    filter.PageSize
                });
            }
            catch
            {
                return Response.Fail("Failed to load E-Sales product information.");
            }
        }

        public BaseResponse GetById(int id)
        {
            if (id <= 0)
                return Response.Fail("Invalid E-Sales product information ID.");

            try
            {
                var row = _repository.GetById(id);
                return row == null
                    ? Response.Fail("E-Sales product information was not found.")
                    : Response.Ok(row);
            }
            catch
            {
                return Response.Fail("Failed to load E-Sales product information.");
            }
        }

        public BaseResponse Update(ESalesProductInfoUpdateDao model)
        {
            if (model == null || model.ProductMaterialInfoIntrigrationId <= 0)
                return Response.Fail("Invalid E-Sales product information.");

            var errors = ValidateUpdate(model);
            if (errors.Count > 0)
                return Response.Fail("Invalid E-Sales product information.", errors);

            try
            {
                bool saved = _repository.Update(model, out int affectedRows);
                if (!saved || affectedRows <= 0)
                    return Response.Fail("E-Sales product information was not found or was not updated.");

                return Response.Ok(new { AffectedRows = affectedRows }, "E-Sales product information updated successfully.");
            }
            catch
            {
                return Response.Fail("Failed to update E-Sales product information.");
            }
        }

        private static List<string> ValidateUpdate(ESalesProductInfoUpdateDao model)
        {
            var errors = new List<string>();
            if (model.TPPrice < 0 || model.MRPPrice < 0 || model.CostPrice < 0 || model.Convertion < 0)
                errors.Add("Price and conversion values cannot be negative.");

            return errors;
        }
    }
}
