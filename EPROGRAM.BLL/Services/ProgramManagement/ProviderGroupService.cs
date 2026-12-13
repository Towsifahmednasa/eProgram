using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProgramManagement
{
    public class ProviderGroupService : IProviderGroupService
    {
        private readonly ProviderGroupRepository _repo;
        private readonly ProviderGroupValidator _validator;

        public ProviderGroupService(ProviderGroupRepository repo)
        {
            _repo = repo;
            _validator = new ProviderGroupValidator(_repo);
        }

        public BaseResponse GetAll(bool onlyActive)
        {
            try { return Response.Ok(_repo.GetAll(onlyActive)); }
            catch (Exception ex) { return Response.Fail("Failed to load provider groups.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Provider group not found.");
                return Response.Ok(data);
            }
            catch (Exception ex) { return Response.Fail("Failed to load provider group.", new List<string> { ex.Message }); }
        }

        public BaseResponse Save(ProviderGroupDao model, int currentUserId)
        {
            try
            {
                var vr = _validator.Validate(model);
                if (!vr.IsValid)
                    return Response.Fail("Validation failed.", vr.Errors.Select(e => e.ErrorMessage).ToList());

                bool isNew = model.ProviderGroupId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.ProviderGroupId = newId;
                    return Response.Ok(model, "Provider group created successfully.");
                }
                else
                {
                    // Guard: Active → Inactive blocked if active program mapping exists (same as Designation)
                    var current = _repo.GetById(model.ProviderGroupId);
                    if (current == null) return Response.Fail("Provider group not found.");

                    bool goingInactive = current.IsActive && !model.IsActive;
                    if (goingInactive && current.HasActiveProgram)
                    {
                        return Response.Fail(
                            "Cannot inactivate this provider group while active programs are linked.",
                            new List<string> { "Please inactivate/unlink program mappings first." }
                        );
                    }

                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok) return Response.Fail("Update failed.");
                    return Response.Ok(model, "Provider group updated successfully.");
                }
            }
            catch (Exception ex) { return Response.Fail("Failed to save provider group.", new List<string> { ex.Message }); }
        }

        // legacy
        public BaseResponse SoftDelete(int id, int currentUserId)
        {
            try
            {
                bool ok = _repo.SoftDelete(id, currentUserId);
                if (!ok) return Response.Fail("Delete failed.");
                return Response.Ok(true, "Provider group inactivated successfully.");
            }
            catch (Exception ex) { return Response.Fail("Failed to delete provider group.", new List<string> { ex.Message }); }
        }

        // NEW smart delete
        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Provider group not found.");

                var (ok, mode, message) = _repo.DeleteSmart(id, currentUserId);
                if (!ok) return Response.Fail(message);

                return Response.Ok(new { Mode = mode }, message);
            }
            catch (Exception ex) { return Response.Fail("Failed to delete provider group.", new List<string> { ex.Message }); }
        }
    }

}
