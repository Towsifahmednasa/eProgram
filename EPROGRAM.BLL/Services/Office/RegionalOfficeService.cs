using EPROGRAM.BLL.Interfaces.Office;
using EPROGRAM.BLL.Validators.Office;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.Office.EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.Office
{
    public class RegionalOfficeService : IRegionalOfficeService
    {
        private readonly RegionalOfficeRepository _repo;
        private readonly DivisionalOfficeRepository _divRepo;
        private readonly AreaOfficeRepository _areaRepo;          // ✅ child repo
        private readonly RegionalOfficeValidator _validator;

        public RegionalOfficeService(
            RegionalOfficeRepository repo,
            DivisionalOfficeRepository divRepo,
            AreaOfficeRepository areaRepo)
        {
            _repo = repo;
            _divRepo = divRepo;
            _areaRepo = areaRepo;
            _validator = new RegionalOfficeValidator(_repo);
        }

        public BaseResponse GetAll()
        {
            try
            {
                var list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load regional offices.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int regionalOfficeId)
        {
            try
            {
                var item = _repo.GetById(regionalOfficeId);
                if (item == null)
                    return Response.Fail("Regional Office not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load regional office.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByDivisional(int divisionalOfficeId)
        {
            try
            {
                var list = _repo.GetByDivisional(divisionalOfficeId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load regional offices for the selected division.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(RegionalOfficeDao model, int currentUserId)
        {
            try
            {
                // 1) Validate
                ValidationResult result = _validator.Validate(model);
                if (!result.IsValid)
                    return Response.Fail("Validation failed.", result.Errors.Select(e => e.ErrorMessage).ToList());

                bool isNew = model.RegionalOfficeId == 0;

                // 2) Parent divisional check
                var parent = _divRepo.GetById(model.DivisionalOfficeId);
                if (parent == null)
                    return Response.Fail("Invalid divisional office.", new List<string> { "Parent divisional office not found." });

                if (!parent.IsActive && model.IsActive)
                {
                    return Response.Fail(
                        "Operation blocked. Parent divisional office is inactive.",
                        new List<string> {
                            "Parent divisional office is inactive.",
                            "Active regional offices are not allowed under an inactive division.",
                            "Reactivate divisional office or save regional as inactive."
                        });
                }

                // 3) ✅ Child rule (EDIT): Active -> Inactive blocked if Active Area exists
                if (!isNew)
                {
                    var existing = _repo.GetById(model.RegionalOfficeId);
                    if (existing == null)
                        return Response.Fail("Regional Office not found.");

                    if (existing.IsActive && !model.IsActive)
                    {
                        bool hasActiveArea = _areaRepo.HasActiveByRegional(model.RegionalOfficeId);
                        if (hasActiveArea)
                        {
                            return Response.Fail(
                                "Cannot inactivate this regional office while active area offices exist.",
                                new List<string> {
                                    "Active area offices are linked with this regional office.",
                                    "Please inactivate or reassign all area offices before inactivating this regional office."
                                });
                        }
                    }
                }

                // 4) Insert/Update
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.RegionalOfficeId = newId;
                    return Response.Ok(model, "Regional Office created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok) return Response.Fail("Update failed.");
                    return Response.Ok(model, "Regional Office updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save regional office.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int regionalOfficeId, int currentUserId)
        {
            try
            {
                var regional = _repo.GetById(regionalOfficeId);
                if (regional == null)
                    return Response.Fail("Regional Office not found.");

                // Parent divisional must be active for edit/delete
                var parent = _divRepo.GetById(regional.DivisionalOfficeId);
                if (parent == null)
                    return Response.Fail("Invalid divisional office.", new List<string> { "Parent divisional office not found." });

                if (!parent.IsActive)
                {
                    return Response.Fail(
                        "Operation blocked. Parent divisional office is inactive.",
                        new List<string> {
                            "The parent divisional office is inactive.",
                            "Edit/Delete operations are locked while parent is inactive."
                        });
                }

                // ✅ Child decision like Divisional:
                bool hasAnyArea = _areaRepo.HasAnyByRegional(regionalOfficeId);
                bool hasActiveArea = _areaRepo.HasActiveByRegional(regionalOfficeId);

                // 1) No child -> HARD DELETE (optional)
                if (!hasAnyArea)
                {
                    bool okHard = _repo.HardDelete(regionalOfficeId);
                    if (!okHard) return Response.Fail("Delete failed.");
                    return Response.Ok(true, "Regional office deleted successfully. No area offices were linked.");
                }

                // 2) Has active child -> BLOCK
                if (hasActiveArea)
                {
                    return Response.Fail(
                        "Cannot inactivate or delete this regional office while active area offices exist.",
                        new List<string> {
                            "Active area offices are linked with this regional office.",
                            "Please inactivate or reassign all area offices first."
                        });
                }

                // 3) Has child but all inactive -> SOFT DELETE (inactivate parent)
                bool okSoft = _repo.SoftDelete(regionalOfficeId, currentUserId);
                if (!okSoft) return Response.Fail("Delete failed.");
                return Response.Ok(true, "Regional office inactivated successfully. All area offices under it are already inactive.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete regional office.", new List<string> { ex.Message });
            }
        }
    }
}
