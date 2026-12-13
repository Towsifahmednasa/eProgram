using EPROGRAM.BLL.Interfaces.Training;
using EPROGRAM.DAL.Repositories.Training;
using EPROGRAM.DAO.Entities.Training;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.Training
{
    public class TrainingInfoService : ITrainingInfo
    {
        private readonly TrainingInfoRepository _repo;

        public TrainingInfoService(TrainingInfoRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetAll(int? loginUserId = null)
        {
            try { return Response.Ok(_repo.GetAll(loginUserId)); }
            catch (Exception ex) { return Response.Fail("Failed to load training list.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetByIdWithDetails(int trainingInfoMasterId)
        {
            try
            {
                var header = _repo.GetById(trainingInfoMasterId);
                if (header == null) return Response.Fail("Training entry not found.");

                int actualMasterId = header.TrainingInfoMasterId;
                header.Trainers = _repo.GetTrainers(actualMasterId);
                header.Costs = _repo.GetCosts(actualMasterId);
                header.Materials = _repo.GetMaterials(actualMasterId);
                header.Participants = _repo.GetParticipants(actualMasterId);
                header.ApprovalFlows = _repo.GetApprovalFlows(actualMasterId);
                header.Attendances = _repo.GetAttendance(actualMasterId);

                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load training entry.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL()
        {
            try { return Response.Ok(_repo.GetProgramDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load programs.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetTrainingTeamDDL()
        {
            try { return Response.Ok(_repo.GetTrainingTeamDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load training teams.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetCostParticularDDL()
        {
            try { return Response.Ok(_repo.GetCostParticularDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load cost particulars.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetProductDDL()
        {
            try { return Response.Ok(_repo.GetProductDDL()); }
            catch (Exception ex) { return Response.Fail("Failed to load products.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetProviderTrainingList(string? trainingType)
        {
            try { return Response.Ok(_repo.GetProviderTrainingList(trainingType)); }
            catch (Exception ex) { return Response.Fail("Failed to load participants.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetTrainingEntryProgramWiseUserDropdown()
        {
            try { return Response.Ok(_repo.GetTrainingEntryProgramWiseUserDropdown()); }
            catch (Exception ex) { return Response.Fail("Failed to load users for program.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetPoFoUserDDL(int? programId)
        {
            try { return Response.Ok(_repo.GetPoFoUserDDL(programId)); }
            catch (Exception ex) { return Response.Fail("Failed to load PO/FO users.", new List<string> { ex.Message }); }
        }

        public BaseResponse Cancel(int trainingInfoMasterId, int currentUserId, string? remarks = null)
        {
            try
            {
                bool ok = _repo.CancelTraining(trainingInfoMasterId, currentUserId, remarks);
                if (!ok) return Response.Fail("Cancel failed.");
                return Response.Ok(true, "Training cancelled successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to cancel training.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int trainingInfoMasterId, int currentUserId)
        {
            try
            {
                bool ok = _repo.Delete(trainingInfoMasterId);
                if (!ok) return Response.Fail("Delete failed.");
                return Response.Ok(true, "Training entry deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete training entry.", new List<string> { ex.Message });
            }
        }
    }
}
