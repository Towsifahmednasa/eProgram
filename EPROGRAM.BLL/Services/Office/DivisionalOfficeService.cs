using System;
using System.Collections.Generic;
using System.Linq;                     // 👈 for Any / Select

using EPROGRAM.BLL.Interfaces.Office;
using EPROGRAM.BLL.Validators.Office;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.Office.EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using FluentValidation;
using FluentValidation.Results;

namespace EPROGRAM.BLL.Services.Office
{
    public class DivisionalOfficeService : IDivisionalOfficeService
    {
        private readonly DivisionalOfficeRepository _repo;
        private readonly RegionalOfficeRepository _regionalRepo;   // 👈 child repo
        private readonly DivisionalOfficeValidator _validator;

        public DivisionalOfficeService(
            DivisionalOfficeRepository repo,
            RegionalOfficeRepository regionalRepo)
        {
            _repo = repo;
            _regionalRepo = regionalRepo;
            _validator = new DivisionalOfficeValidator(_repo);      // duplicate check etc.
        }

        public BaseResponse GetAll()
        {
            try
            {
                List<DivisionalOfficeDao> list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load divisional offices.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Divisional Office not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load divisional office.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(DivisionalOfficeDao model, int currentUserId)
        {
            try
            {
                // 🔹 FluentValidation (includes duplicate-name check)
                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors
                                   .Select(e => e.ErrorMessage)
                                   .ToList();

                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.DivisionalOfficeId == 0;

                // 🔹 EXTRA RULE: Edit mode → block inactivate when active regionals exist
                if (!isNew)
                {
                    // Load current DB state
                    var existing = _repo.GetById(model.DivisionalOfficeId);
                    if (existing == null)
                    {
                        return Response.Fail("Divisional Office not found.");
                    }

                    // trying to go from Active -> Inactive ?
                    if (existing.IsActive && !model.IsActive)
                    {
                        // Check if any ACTIVE regional offices are under this division
                        var childRegionals = _regionalRepo.GetByDivisional(model.DivisionalOfficeId)
                                           ?? new List<RegionalOfficeDao>();

                        bool hasAnyActiveChild = childRegionals.Any(r => r.IsActive);

                        if (hasAnyActiveChild)
                        {
                            var details = new List<string>
                    {
                        "Active regional offices are linked with this divisional office.",
                        "Please inactivate or reassign all regional offices before inactivating this division."
                    };

                            return Response.Fail(
                                "Cannot inactivate or delete this divisional office while active regional offices exist.",
                                details
                            );
                        }
                    }
                }

                // 🔹 Insert or Update as before
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.DivisionalOfficeId = newId;

                    return Response.Ok(model, "Divisional Office created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);

                    if (!ok)
                    {
                        return Response.Fail("Update failed.",
                            new List<string> { "Database update returned false." });
                    }

                    return Response.Ok(model, "Divisional Office updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save divisional office.",
                    new List<string> { ex.Message });
            }
        }


        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                // Load children once

                var childRegionals = _regionalRepo.GetByDivisional(id)
                                   ?? new List<RegionalOfficeDao>();

                bool hasAnyChild = childRegionals.Any();
                bool hasAnyActiveChild = childRegionals.Any(r => r.IsActive);

                // 1) No child → HARD DELETE
                if (!hasAnyChild)
                {
                    bool ok = _repo.HardDelete(id);
                    if (!ok)
                    {
                        return Response.Fail("Delete failed.",
                            new List<string> { "No record was removed from database." });
                    }

                    return Response.Ok(true,
                        "Divisional office deleted successfully. No regional offices were linked.");
                }

                // 2) Has child AND at least one ACTIVE → BLOCK
                if (hasAnyActiveChild)
                {
                    var details = new List<string>
            {
                "Active regional offices are linked with this divisional office.",
                "Please inactivate or reassign all regional offices before inactivating or deleting this division."
            };

                    return Response.Fail(
                        "Cannot inactivate or delete this divisional office while active regional offices exist.",
                        details
                    );
                }

                // 3) Has child but ALL are INACTIVE → SOFT DELETE (inactivate parent)
                bool softOk = _repo.SoftDelete(id, currentUserId);
                if (!softOk)
                {
                    return Response.Fail("Delete failed.",
                        new List<string> { "Divisional office could not be inactivated." });
                }

                return Response.Ok(
                    true,
                    "Divisional office inactivated successfully. All regional offices under it are already inactive."
                );
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete divisional office.",
                    new List<string> { ex.Message });
            }
        }



    }
}
