using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProgramManagement
{
    public class DonorService : IDonorService
    {
        private readonly DonorRepository _repo;
        private readonly DonorValidator _validator;

        public DonorService(DonorRepository repo)
        {
            _repo = repo;
            _validator = new DonorValidator(_repo);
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
                return Response.Fail("Failed to load donors.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int donorId)
        {
            try
            {
                var donor = _repo.GetById(donorId);
                if (donor == null)
                    return Response.Fail("Donor not found.");

                return Response.Ok(donor);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load donor.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(DonorDao model, int currentUserId)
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

                if (model.DonorId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.DonorId = newId;
                    return Response.Ok(model, "Donor created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok)
                        return Response.Fail("Update failed.");

                    return Response.Ok(model, "Donor updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save donor.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SoftDelete(int donorId, int currentUserId)
        {
            try
            {
                bool ok = _repo.SoftDelete(donorId, currentUserId);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "Donor inactivated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete donor.",
                    new List<string> { ex.Message });
            }
        }
    }
}
