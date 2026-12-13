using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProgramManagement
{
    public class ProviderGroupDescriptionService : IProviderGroupDescriptionService
    {
        private readonly ProviderGroupDescriptionRepository _repo;
        private readonly ProviderGroupDescriptionValidator _validator;

        public ProviderGroupDescriptionService(ProviderGroupDescriptionRepository repo)
        {
            _repo = repo;
            _validator = new ProviderGroupDescriptionValidator(_repo);
        }

        public BaseResponse GetAll(bool onlyActive)
        {
            try
            {
                var list = _repo.GetAll(onlyActive);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider group descriptions.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Provider group description not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider group description.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(ProviderGroupDescriptionDao model, int currentUserId)
        {
            try
            {
                var validation = _validator.Validate(model);
                if (!validation.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var e in validation.Errors)
                        errors.Add(e.ErrorMessage);

                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.ProviderGroupDescriptionId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.EntryDate = DateTime.Now;

                    int newId = _repo.Insert(model);
                    model.ProviderGroupDescriptionId = newId;

                    return Response.Ok(model, "Provider group description created successfully.");
                }

                if (model.IsActive == false)
                {
                    if (_repo.HasActiveProgram(model.ProviderGroupDescriptionId))
                    {
                        return Response.Fail(
                            "Cannot inactivate: active programs are linked to this description.",
                            new List<string> { "Active programs exist under this description." }
                        );
                    }
                }

                if (string.IsNullOrWhiteSpace(model.DescriptionCode))
                {
                    var existing = _repo.GetById(model.ProviderGroupDescriptionId);
                    if (existing != null)
                        model.DescriptionCode = existing.DescriptionCode;
                }

                model.UpdateBy = currentUserId;
                model.UpdateDate = DateTime.Now;

                bool ok = _repo.Update(model);
                if (!ok) return Response.Fail("Failed to update provider group description.");

                return Response.Ok(model, "Provider group description updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save provider group description.",
                    new List<string> { ex.Message });
            }
        }
    }
}
