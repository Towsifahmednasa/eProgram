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
    public class AcademicQualificationService : IAcademicQualificationService
    {
        private readonly AcademicQualificationRepository _repo;
        private readonly AcademicQualificationValidator _validator;

        public AcademicQualificationService(AcademicQualificationRepository repo)
        {
            _repo = repo;
            _validator = new AcademicQualificationValidator(_repo);
        }

        public BaseResponse GetAll(bool onlyActive)
        {
            try { return Response.Ok(_repo.GetAll(onlyActive)); }
            catch (Exception ex) { return Response.Fail("Failed to load academic qualifications.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Academic qualification not found.");
                return Response.Ok(data);
            }
            catch (Exception ex) { return Response.Fail("Failed to load academic qualification.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetLinkageStatus(int id)
        {
            try
            {
                return Response.Ok(_repo.HasLinkedProviders(id));
            }
            catch (Exception ex) { return Response.Fail("Failed to load academic qualification linkage status.", new List<string> { ex.Message }); }
        }

        public BaseResponse Save(AcademicQualificationDao model, int currentUserId)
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
                    return Response.Ok(model, "Academic qualification created successfully.");
                }

                var existing = _repo.GetById(model.QualificationId);
                if (existing == null) return Response.Fail("Academic qualification not found.");

                if (existing.IsActive && !model.IsActive && _repo.HasLinkedProviders(model.QualificationId))
                    return Response.Fail("Cannot inactivate this academic qualification while providers are linked.");

                model.UpdateBy = currentUserId;
                bool ok = _repo.Update(model);
                if (!ok) return Response.Fail("Update failed.");
                return Response.Ok(model, "Academic qualification updated successfully.");
            }
            catch (Exception ex) { return Response.Fail("Failed to save academic qualification.", new List<string> { ex.Message }); }
        }

        public BaseResponse SoftDelete(int id, int currentUserId)
        {
            try
            {
                if (_repo.HasLinkedProviders(id))
                    return Response.Fail("Cannot inactivate this academic qualification while providers are linked.");

                bool ok = _repo.SoftDelete(id, currentUserId);
                if (!ok) return Response.Fail("Delete failed.");
                return Response.Ok(true, "Academic qualification inactivated successfully.");
            }
            catch (Exception ex) { return Response.Fail("Failed to delete academic qualification.", new List<string> { ex.Message }); }
        }

        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Academic qualification not found.");

                var (ok, mode, message) = _repo.DeleteSmart(id, currentUserId);
                if (!ok) return Response.Fail(message);

                return Response.Ok(new { Mode = mode }, message);
            }
            catch (Exception ex) { return Response.Fail("Failed to delete academic qualification.", new List<string> { ex.Message }); }
        }
    }
}
