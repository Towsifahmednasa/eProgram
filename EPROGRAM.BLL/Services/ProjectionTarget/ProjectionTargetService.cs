using EPROGRAM.BLL.Interfaces.ProjectionTarget;
using EPROGRAM.BLL.Validators.ProjectionTarget;
using EPROGRAM.DAL.Repositories.ProjectionTarget;
using EPROGRAM.DAO.Entities.ProjectionTarget;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.ProjectionTarget
{
    public class ProjectionTargetService : IProjectionTarget
    {
        private readonly ProjectionTargetRepository _repo;
        private readonly ProjectionTargetValidator _validator;

        public ProjectionTargetService(ProjectionTargetRepository repo)
        {
            _repo = repo;
            _validator = new ProjectionTargetValidator();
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

        public BaseResponse SaveWithDetails(ProjectionTargetDao model, int currentUserId)
        {
            try
            {
                bool isNew = model.ProjectionTargetMasterId == 0;

                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors.Select(x => x.ErrorMessage).Distinct().ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                if (_repo.IsCombinationExists(model.FinancialYearId, model.ProductId, model.ProjectionTargetMasterId))
                {
                    return Response.Fail("This product already has a projection target for the selected financial year.");
                }

                model.Details = (model.Details ?? new List<ProjectionTargetDetailDao>())
                    .Where(x => x.MonthSequence > 0)
                    .OrderBy(x => x.MonthSequence)
                    .ToList();

                decimal total = model.Details.Sum(x => x.TargetAmount);
                if (Math.Round(total, 2) != Math.Round(model.YearlyTarget, 2))
                {
                    return Response.Fail("Monthly target total must match target amount.");
                }

                decimal totalQuantity = model.Details.Sum(x => x.TargetQty);
                if (Math.Round(totalQuantity, 2) != Math.Round(model.Quantity, 2))
                {
                    return Response.Fail("Monthly quantity total must match quantity.");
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
