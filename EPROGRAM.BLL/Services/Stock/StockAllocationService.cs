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
    public class StockAllocationService : IStockAllocation
    {
        private readonly StockAllocationRepository _repo;
        private readonly StockAllocationValidator _validator;

        public StockAllocationService(StockAllocationRepository repo)
        {
            _repo = repo;
            _validator = new StockAllocationValidator();
        }

        public BaseResponse GetAll()
        {
            try { return Response.Ok(_repo.GetAll()); }
            catch (Exception ex) { return Response.Fail("Failed to load stock allocation list.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetByIdWithDetails(int materialAssignMasterId)
        {
            try
            {
                var header = _repo.GetById(materialAssignMasterId);
                if (header == null) return Response.Fail("Stock allocation not found.");

                header.Details = _repo.GetDetails(materialAssignMasterId);
                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load stock allocation.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAreaOfficeDDL()
        {
            try { return Response.Ok(_repo.GetAreaOfficeDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load area offices.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetFieldForceDDL()
        {
            try { return Response.Ok(_repo.GetFieldForceDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load field force.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetAreaOfficeProducts(int areaOfficeId)
        {
            try { return Response.Ok(_repo.GetAreaOfficeProducts(areaOfficeId)); }
            catch (Exception ex) { return Response.Fail("Failed to load available products.", new List<string> { ex.Message }); }
        }

        public BaseResponse SaveWithDetails(StockAllocationDao model, int currentUserId)
        {
            try
            {
                // normalize details
                model.Details = (model.Details ?? new List<StockAllocationDetailDao>())
                    .Where(d => d.ProductId > 0 && d.AssignQuantity > 0)
                    .ToList();

                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors.Select(x => x.ErrorMessage).Distinct().ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.MaterialAssignMasterId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.InsertMaster(model);
                    model.MaterialAssignMasterId = newId;
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.UpdateMaster(model);
                    if (!ok) return Response.Fail("Update failed.");
                }

                // replace details
                _repo.DeleteDetails(model.MaterialAssignMasterId);
                foreach (var d in model.Details)
                {
                    _repo.InsertDetail(model.MaterialAssignMasterId, d.ProductId, d.AssignQuantity);
                }

                return Response.Ok(model, isNew ? "Stock Allocation created successfully." : "Stock Allocation updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save stock allocation.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int materialAssignMasterId, int currentUserId)
        {
            try
            {
                bool ok = _repo.Delete(materialAssignMasterId);
                if (!ok) return Response.Fail("Delete failed.");
                return Response.Ok(true, "Stock Allocation deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete stock allocation.", new List<string> { ex.Message });
            }
        }
        public BaseResponse GetProductDDL()
        {
            try { return Response.Ok(_repo.GetProductDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load products.", new List<string> { ex.Message }); }
        }
    }
}
