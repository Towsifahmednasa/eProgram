using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.Provider
{
    public class ProviderDropoutReasonService : IProviderDropoutReasonService
    {
        private readonly ProviderDropoutReasonRepository _repo;

        public ProviderDropoutReasonService(ProviderDropoutReasonRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetAll()
        {
            try
            {
                List<ProviderDropoutReasonDao> list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider dropout reasons.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Provider dropout reason not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider dropout reason.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(ProviderDropoutReasonDao model, int currentUserId)
        {
            try
            {
                if (model == null)
                    return Response.Fail("Invalid data provided.");

                if (string.IsNullOrWhiteSpace(model.DropoutReasonName))
                    return Response.Fail("Validation failed.", new List<string> { "Dropout Reason Name is required." });

                string trimmedName = model.DropoutReasonName.Trim();
                if (trimmedName.Length > 200)
                    return Response.Fail("Validation failed.", new List<string> { "Dropout Reason Name cannot exceed 200 characters." });

                // Check duplicate name
                bool exists = _repo.IsNameExists(trimmedName, model.DropoutReasonId);
                if (exists)
                    return Response.Fail("Validation failed.", new List<string> { $"Dropout reason name '{trimmedName}' already exists." });

                bool isNew = model.DropoutReasonId <= 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.DropoutReasonName = trimmedName;
                    int newId = _repo.Insert(model);
                    if (newId <= 0)
                        return Response.Fail("Failed to save provider dropout reason.");

                    model.DropoutReasonId = newId;
                    return Response.Ok(model, "Provider dropout reason saved successfully.");
                }
                else
                {
                    var existing = _repo.GetById(model.DropoutReasonId);
                    if (existing != null && existing.IsActive && !model.IsActive)
                    {
                        if (existing.HasLinkedRequests || existing.LinkedRequestCount > 0)
                        {
                            return Response.Fail("Validation failed.", new List<string> { "Cannot inactivate this dropout reason because dropout requests are linked to it." });
                        }
                    }

                    model.UpdateBy = currentUserId;
                    model.DropoutReasonName = trimmedName;
                    bool updated = _repo.Update(model);
                    if (!updated)
                        return Response.Fail("Failed to update provider dropout reason.");

                    return Response.Ok(model, "Provider dropout reason updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save provider dropout reason.",
                    new List<string> { ex.Message });
            }
        }
    }
}
