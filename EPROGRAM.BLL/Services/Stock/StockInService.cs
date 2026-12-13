using EPROGRAM.BLL.Interfaces.StockIn;
using EPROGRAM.BLL.Validators.StockIn;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.StockIn;
using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Services.StockIn
{
    public class StockInService : IStockIn
    {
        private readonly StockInRepository _repo;
        private readonly StockInValidator _validator;

        public StockInService(StockInRepository repo)
        {
            _repo = repo;
            _validator = new StockInValidator();
        }

        public BaseResponse GetAll()
        {
            try
            {
                return Response.Ok(_repo.GetAll());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load stock in list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByIdWithDetails(int stockMasterId)
        {
            try
            {
                var header = _repo.GetById(stockMasterId);
                if (header == null) return Response.Fail("Stock entry not found.");

                header.Details = _repo.GetDetails(stockMasterId);
                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load stock entry.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAreaOfficeDDL()
        {
            try { return Response.Ok(_repo.GetAreaOfficeDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load area offices.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetProductDDL()
        {
            try { return Response.Ok(_repo.GetProductDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load products.", new List<string> { ex.Message }); }
        }

        //public BaseResponse SaveWithDetails(StockInDao model, int currentUserId)
        //{
        //    var db = new DataAccessManager();
        //    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
        //    try
        //    {
        //        // validation
        //        ValidationResult vr = _validator.Validate(model);
        //        if (!vr.IsValid)
        //        {
        //            var errors = vr.Errors.Select(x => x.ErrorMessage).Distinct().ToList();
        //            return Response.Fail("Validation failed.", errors);
        //        }

        //        // normalize details (remove empty)
        //        var details = (model.Details ?? new List<StockInDetailDao>())
        //            .Where(d => d.ProductId > 0 && d.Qty > 0)
        //            .ToList();

        //        bool isNew = model.StockMasterId == 0;
        //        int newId = 0;
        //        if (isNew)
        //        {
        //            model.EntryBy = currentUserId;
        //            newId = _repo.InsertMaster(model);
        //            model.StockMasterId = newId;
        //        }
        //        else
        //        {
        //            model.UpdateBy = currentUserId;
        //            bool ok = _repo.UpdateMaster(model);
        //            if (!ok) return Response.Fail("Update failed.");
        //        }

        //        // replace details
        //        //_repo.DeleteDetails(model.StockMasterId);
        //        if (newId > 0) 
        //        {
        //            foreach (var d in details)
        //            {
        //                _repo.InsertDetail(model.StockMasterId, d.ProductId, d.Qty);
        //            }
        //            return Response.Ok(model, isNew ? "Stock In created successfully." : "Stock In updated successfully.");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        db.SqlConnectionClose(true);
        //        return Response.Fail("Failed to save stock entry.", new List<string> { ex.Message });
        //    }
        //    finally { db.SqlConnectionClose(true); }

        //}
        public BaseResponse SaveWithDetails(StockInDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                // validation
                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors.Select(x => x.ErrorMessage).Distinct().ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                // normalize details (remove empty)
                var details = (model.Details ?? new List<StockInDetailDao>())
                    .Where(d => d.ProductId > 0 && d.Qty > 0)
                    .ToList();

                bool isNew = model.StockMasterId == 0;

                // 1) Save master
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.InsertMaster(model);
                    if (newId <= 0) return Response.Fail("Insert failed.");

                    model.StockMasterId = newId;
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.UpdateMaster(model);
                    if (!ok) return Response.Fail("Update failed.");
                }

                // 2) Replace details (both for new & update)
                _repo.DeleteDetails(model.StockMasterId);

                foreach (var d in details)
                {
                    _repo.InsertDetail(model.StockMasterId, d.ProductId, d.Qty);
                }

                return Response.Ok(model, isNew ? "Stock In created successfully." : "Stock In updated successfully.");
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return Response.Fail("Failed to save stock entry.", new List<string> { ex.Message });
            }
            finally
            {
                db.SqlConnectionClose(true);
            }
        }

        public BaseResponse Delete(int stockMasterId, int currentUserId)
        {
            try
            {
                bool ok = _repo.Delete(stockMasterId);
                if (!ok) return Response.Fail("Delete failed.");

                return Response.Ok(true, "Stock entry deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete stock entry.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveProductWiseAllocation(ProductWiseStockInDao model, int currentUserId)
        {
            if (model == null) return Response.Fail("Invalid data.");
            var errors = new List<string>();
            if (model.ProductId <= 0) errors.Add("Product is required.");
            if (string.IsNullOrWhiteSpace(model.ChallanNo)) errors.Add("Challan No is required.");
            if (model.ChallanDate == null && model.StockInDate == null) errors.Add("Challan Date is required.");

            var validAllocations = (model.Allocations ?? new List<AreaOfficeStockAllocationDao>())
                .Where(x => x.AreaOfficeId > 0 && x.Qty > 0)
                .ToList();

            if (validAllocations.Count == 0)
                errors.Add("Please enter quantity for at least one Area Office.");

            if (errors.Count > 0)
                return Response.Fail("Validation failed.", errors);

            try
            {
                bool ok = _repo.SaveProductWiseAllocation(model, currentUserId);
                if (!ok) return Response.Fail("Failed to save product wise allocation.");
                return Response.Ok(true, "Product wise allocation saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save product wise allocation.", new List<string> { ex.Message });
            }
        }
    }
}
