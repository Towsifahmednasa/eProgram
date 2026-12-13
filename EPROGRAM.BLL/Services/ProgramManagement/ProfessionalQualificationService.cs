using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProgramManagement
{
    public class ProfessionalQualificationService : IProfessionalQualificationService
    {
        private readonly ProfessionalQualificationRepository _repo;
        private readonly ProfessionalQualificationValidator _validator;

        public ProfessionalQualificationService(ProfessionalQualificationRepository repo)
        {
            _repo = repo;
            _validator = new ProfessionalQualificationValidator(_repo);
        }

        public BaseResponse GetAll(bool onlyActive)
        {
            try { return Response.Ok(_repo.GetAll(onlyActive)); }
            catch (Exception ex) { return Response.Fail("Failed to load professional qualifications.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Professional qualification not found.");
                return Response.Ok(data);
            }
            catch (Exception ex) { return Response.Fail("Failed to load professional qualification.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetLinkageStatus(int id)
        {
            try
            {
                return Response.Ok(_repo.HasLinkedProviders(id));
            }
            catch (Exception ex) { return Response.Fail("Failed to load professional qualification linkage status.", new List<string> { ex.Message }); }
        }

        public BaseResponse Save(ProfessionalQualificationDao model, int currentUserId)
        {
            try
            {
                var vr = _validator.Validate(model);
                if (!vr.IsValid)
                    return Response.Fail("Validation failed.", vr.Errors.Select(e => e.ErrorMessage).ToList());

                bool isNew = model.QualificationId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.QualificationId = newId;
                    return Response.Ok(model, "Professional qualification created successfully.");
                }

                var existing = _repo.GetById(model.QualificationId);
                if (existing == null) return Response.Fail("Professional qualification not found.");

                if (existing.IsActive && !model.IsActive && _repo.HasLinkedProviders(model.QualificationId))
                    return Response.Fail("Cannot inactivate this professional qualification while providers are linked.");

                model.UpdateBy = currentUserId;
                bool ok = _repo.Update(model);
                if (!ok) return Response.Fail("Update failed.");
                return Response.Ok(model, "Professional qualification updated successfully.");
            }
            catch (Exception ex) { return Response.Fail("Failed to save professional qualification.", new List<string> { ex.Message }); }
        }

        public BaseResponse SoftDelete(int id, int currentUserId)
        {
            try
            {
                if (_repo.HasLinkedProviders(id))
                    return Response.Fail("Cannot inactivate this professional qualification while providers are linked.");

                bool ok = _repo.SoftDelete(id, currentUserId);
                if (!ok) return Response.Fail("Delete failed.");
                return Response.Ok(true, "Professional qualification inactivated successfully.");
            }
            catch (Exception ex) { return Response.Fail("Failed to delete professional qualification.", new List<string> { ex.Message }); }
        }

        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Professional qualification not found.");

                var (ok, mode, message) = _repo.DeleteSmart(id, currentUserId);
                if (!ok) return Response.Fail(message);

                return Response.Ok(new { Mode = mode }, message);
            }
            catch (Exception ex) { return Response.Fail("Failed to delete professional qualification.", new List<string> { ex.Message }); }
        }
    }
}
