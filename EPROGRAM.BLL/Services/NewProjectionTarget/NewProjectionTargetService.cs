using EPROGRAM.BLL.Interfaces.NewProjectionTarget;
using EPROGRAM.DAL.Repositories.NewProjectionTarget;
using EPROGRAM.DAO.Entities.NewProjectionTarget;
using EPROGRAM.DAO.Entities.ProjectionTarget;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.NewProjectionTarget
{
    public class NewProjectionTargetService : INewProjectionTarget
    {
        private readonly NewProjectionTargetRepository _repo;

        public NewProjectionTargetService(NewProjectionTargetRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetFinancialYearDDL()
        {
            try
            {
                return Response.Ok(_repo.GetFinancialYearDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load financial year list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProductDDL()
        {
            try
            {
                return Response.Ok(_repo.GetProductDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load product list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAreaOfficeDDL()
        {
            try
            {
                return Response.Ok(_repo.GetAreaOfficeDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load area office list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAll()
        {
            try
            {
                return Response.Ok(_repo.GetAll());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load projection target list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByIdWithDetails(int projectionTargetMasterId)
        {
            try
            {
                var header = _repo.GetById(projectionTargetMasterId);
                if (header == null) return Response.Fail("Projection target not found.");

                header.Details = _repo.GetDetails(projectionTargetMasterId);
                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load projection target.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithDetails(NewProjectionTargetDao model, int currentUserId)
        {
            try
            {
                bool isNew = model.ProjectionTargetMasterId == 0;
                var errors = new List<string>();

                if (model.FinancialYearId <= 0) errors.Add("Financial Year is required.");
                if (model.AreaOfficeId <= 0) errors.Add("Area Office is required.");

                model.Details = (model.Details ?? new List<ProjectionTargetDetailDao>())
                    .Where(x => x.ProductId > 0 && x.TargetQty > 0)
                    .OrderBy(x => x.ProductName)
                    .ToList();

                if (!model.Details.Any())
                {
                    errors.Add("Please enter annual target quantity for at least one product.");
                }

                foreach (var detail in model.Details)
                {
                    if (string.IsNullOrWhiteSpace(detail.ProductName)) errors.Add("Product name is required.");
                    if (detail.TargetAmount < 0) errors.Add("Target amount cannot be negative.");
                }

                if (errors.Any()) return Response.Fail("Validation failed.", errors.Distinct().ToList());

                decimal total = model.Details.Sum(x => x.TargetAmount);
                decimal totalQuantity = model.Details.Sum(x => x.TargetQty);

                model.Quantity = totalQuantity;
                model.YearlyTarget = total;

                var first = model.Details.First();
                model.ProductId = first.ProductId;
                model.ProductCode = first.ProductCode;
                model.ProductName = first.ProductName;
                model.UnitPrice = first.UnitPriceTP;

                if (_repo.IsCombinationExists(model.FinancialYearId, model.AreaOfficeId, model.ProjectionTargetMasterId))
                {
                    return Response.Fail("This area office already has a projection target for the selected financial year.");
                }

                int id = _repo.SaveWithDetails(model, currentUserId);
                model.ProjectionTargetMasterId = id;

                return Response.Ok(model, isNew
                    ? "Projection target created successfully."
                    : "Projection target updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save projection target.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int projectionTargetMasterId, int currentUserId)
        {
            try
            {
                bool ok = _repo.Delete(projectionTargetMasterId);
                if (!ok) return Response.Fail("Delete failed.");

                return Response.Ok(true, "Projection target deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete projection target.", new List<string> { ex.Message });
            }
        }
    }
}
