using EPROGRAM.BLL.Interfaces.Stock;
using EPROGRAM.BLL.Validators.Stock;
using EPROGRAM.DAL.Repositories.Stock;
using EPROGRAM.DAO.Entities.Stock;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.Stock
{
    public class StockPoFoWiseAllocationService : IStockPoFoWiseAllocation
    {
        private readonly StockPoFoWiseAllocationRepository _repo;
        private readonly StockPoFoWiseAllocationValidator _validator;

        public StockPoFoWiseAllocationService(StockPoFoWiseAllocationRepository repo)
        {
            _repo = repo;
            _validator = new StockPoFoWiseAllocationValidator();
        }

        public BaseResponse GetAll()
        {
            try { return Response.Ok(_repo.GetAll()); }
            catch (Exception ex) { return Response.Fail("Failed to load PO / FO allocation list.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetByIdWithDetails(int poFoAssignMasterId)
        {
            try
            {
                var header = _repo.GetById(poFoAssignMasterId);
                if (header == null) return Response.Fail("Allocation record not found.");

                header.Details = _repo.GetDetails(poFoAssignMasterId);
                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load allocation record.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAreaOfficeDDL()
        {
            try { return Response.Ok(_repo.GetAreaOfficeDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load area offices.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetFieldForceDDL(int? areaOfficeId = null, int? loginUserId = null)
        {
            try { return Response.Ok(_repo.GetFieldForceDDL(areaOfficeId, loginUserId)); }
            catch (Exception ex) { return Response.Fail("Failed to load field force.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetAreaOfficeProductsWithCurrentStock(int areaOfficeId, int poFoAssignMasterId = 0)
        {
            try { return Response.Ok(_repo.GetAreaOfficeProductsWithCurrentStock(areaOfficeId, poFoAssignMasterId)); }
            catch (Exception ex) { return Response.Fail("Failed to load area office products with current stock.", new List<string> { ex.Message }); }
        }

        public BaseResponse SaveWithDetails(StockPoFoWiseAllocationDao model, int currentUserId)
        {
            try
            {
                model.Details = (model.Details ?? new List<StockPoFoWiseAllocationDetailDao>())
                    .Where(d => d.ProductId > 0 && d.AssignQuantity > 0)
                    .ToList();

                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors.Select(x => x.ErrorMessage).Distinct().ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.PoFoAssignMasterId == 0;

                int savedId = _repo.SaveWithDetails(model, currentUserId);
                model.PoFoAssignMasterId = savedId;

                return Response.Ok(model, isNew ? "PO / FO Stock Allocation created successfully." : "PO / FO Stock Allocation updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save PO / FO allocation.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int poFoAssignMasterId, int currentUserId)
        {
            try
            {
                bool ok = _repo.Delete(poFoAssignMasterId);
                if (!ok) return Response.Fail("Delete failed.");
                return Response.Ok(true, "PO / FO Stock Allocation deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete PO / FO allocation.", new List<string> { ex.Message });
            }
        }
    }
}
