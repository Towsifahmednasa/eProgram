using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.TrainingTarget;
using EPROGRAM.DAL.Repositories.TrainingTarget;
using EPROGRAM.DAO.Entities.TrainingTarget;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.TrainingTarget
{
    public class TrainingTargetService : ITrainingTarget
    {
        private readonly TrainingTargetRepository _repo;

        public TrainingTargetService(TrainingTargetRepository repo)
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

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetProgramDDL(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program list.", new List<string> { ex.Message });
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
                return Response.Fail("Failed to load training target list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByIdWithDetails(int trainingTargetMasterId)
        {
            try
            {
                var header = _repo.GetById(trainingTargetMasterId);
                if (header == null) return Response.Fail("Training target not found.");

                header.Details = _repo.GetDetails(trainingTargetMasterId);
                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load training target.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithDetails(TrainingTargetDao model, int currentUserId)
        {
            try
            {
                bool isNew = model.TrainingTargetMasterId == 0;
                var errors = new List<string>();

                if (model.FinancialYearId <= 0) errors.Add("Financial Year is required.");
                if (model.ProgramId <= 0) errors.Add("Program is required.");
                model.TrainingType = (model.TrainingType ?? string.Empty).Trim();
                if (!string.Equals(model.TrainingType, "Basic", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(model.TrainingType, "Refresher", StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add("Training Type must be Basic or Refresher.");
                }
                else
                {
                    model.TrainingType = string.Equals(model.TrainingType, "Basic", StringComparison.OrdinalIgnoreCase)
                        ? "Basic"
                        : "Refresher";
                }

                model.Details = (model.Details ?? new List<TrainingTargetDetailDao>())
                    .Where(x => x.AreaOfficeId > 0 && x.TargetQty > 0)
                    .OrderBy(x => x.AreaOfficeName)
                    .ToList();

                if (!model.Details.Any())
                {
                    errors.Add("Please enter target quantity for at least one area office.");
                }

                foreach (var detail in model.Details)
                {
                    if (detail.TargetQty < 0) errors.Add("Target quantity cannot be negative.");
                }

                if (errors.Any()) return Response.Fail("Validation failed.", errors.Distinct().ToList());

                int totalQuantity = model.Details.Sum(x => x.TargetQty);
                model.Quantity = totalQuantity;

                if (_repo.IsCombinationExists(model.FinancialYearId, model.ProgramId, model.TrainingType, model.TrainingTargetMasterId))
                {
                    return Response.Fail("This program and training type already have a target for the selected financial year.");
                }

                int id = _repo.SaveWithDetails(model, currentUserId);
                model.TrainingTargetMasterId = id;

                return Response.Ok(model, isNew
                    ? "Training target created successfully."
                    : "Training target updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save training target.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int trainingTargetMasterId, int currentUserId)
        {
            try
            {
                bool ok = _repo.Delete(trainingTargetMasterId);
                if (!ok) return Response.Fail("Delete failed.");

                return Response.Ok(true, "Training target deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete training target.", new List<string> { ex.Message });
            }
        }
    }
}
