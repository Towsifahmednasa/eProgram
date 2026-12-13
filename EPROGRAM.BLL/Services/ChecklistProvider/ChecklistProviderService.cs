using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.ChecklistProvider;
using EPROGRAM.DAL.Repositories.ChecklistProvider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.DAO.Entities.ChecklistProvider;

namespace EPROGRAM.BLL.Services.ChecklistProvider
{
    public class ChecklistProviderService : IChecklistProvider
    {
        private readonly ChecklistProviderRepository _repository;

        public ChecklistProviderService(ChecklistProviderRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetProviderList(int userId)
        {
            if (userId <= 0)
                return Response.Fail("Invalid user.");

            try
            {
                return Response.Ok(_repository.GetProviderList(userId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist provider list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetSubmissionScreenData(int providerId, int userId)
        {
            if (providerId <= 0 || userId <= 0)
                return Response.Fail("Invalid provider or user.");

            try
            {
                var provider = _repository.GetProviderList(userId)
                    .FirstOrDefault(x => x.ProviderId == providerId);

                if (provider == null)
                    return Response.Fail("Provider was not found or is not assigned to this user.");

                return Response.Ok(_repository.GetSubmissionScreenData(provider, userId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist submission screen.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveSubmission(ChecklistProviderSubmissionSaveDao model, int userId)
        {
            if (model == null || model.ProviderId <= 0 || model.SetId <= 0 || userId <= 0)
                return Response.Fail("Invalid checklist submission.");

            try
            {
                var provider = _repository.GetProviderList(userId)
                    .FirstOrDefault(x => x.ProviderId == model.ProviderId);
                if (provider == null)
                    return Response.Fail("Provider was not found or is not assigned to this user.");

                var screen = _repository.GetSubmissionScreenData(provider, userId);
                var checklistSet = screen.ChecklistSets.FirstOrDefault(x =>
                    x.SetId == model.SetId && x.AssignmentId == model.AssignmentId);
                if (checklistSet == null)
                    return Response.Fail("The selected checklist is not assigned to this provider program.");

                int submissionId = _repository.SaveSubmission(model, provider, checklistSet, userId);
                if (submissionId <= 0)
                    return Response.Fail("Checklist submission could not be saved.");

                return Response.Ok(new { SubmissionId = submissionId }, "Checklist submitted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail(ex.Message);
            }
        }
    }
}
