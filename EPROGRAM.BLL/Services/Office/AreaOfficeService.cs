using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Office;
using EPROGRAM.BLL.Validators.Office;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;

namespace EPROGRAM.BLL.Services.Office
{
    public class AreaOfficeService : IAreaOfficeService
    {
        private readonly AreaOfficeRepository _repo;
        private readonly AreaOfficeValidator _validator;

        public AreaOfficeService(AreaOfficeRepository repo)
        {
            _repo = repo;
            _validator = new AreaOfficeValidator(_repo);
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
                return Response.Fail("Failed to load area offices.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int areaOfficeId)
        {
            try
            {
                var item = _repo.GetById(areaOfficeId);
                if (item == null)
                    return Response.Fail("Area Office not found.");

                // ✅ live relation flags refresh
                item.HasDistrictThanaMapping = _repo.HasDistrictThanaMapping(areaOfficeId);
                item.HasActiveUser = _repo.HasActiveUser(areaOfficeId);

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load area office.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByRegional(int regionalOfficeId)
        {
            try
            {
                var list = _repo.GetByRegional(regionalOfficeId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load area offices for selected regional office.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(AreaOfficeDao model, int currentUserId)
        {
            try
            {
                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                    return Response.Fail("Validation failed.", vr.Errors.Select(e => e.ErrorMessage).ToList());

                // ✅ Parent inactive হলে Active করা যাবে না (SP থেকে parent flags আসবে, না আসলে UI/Controller থেকে block)
                // Safe-side: edit mode এ parent inactive check করার জন্য existing read করবো
                AreaOfficeDao? existing = null;
                if (model.AreaOfficeId > 0)
                    existing = _repo.GetById(model.AreaOfficeId);

                // If existing row returned parent flags
                bool parentDivActive = existing?.DivisionalIsActive ?? true;
                bool parentRegActive = existing?.RegionalIsActive ?? true;

                if (model.IsActive && (!parentDivActive || !parentRegActive))
                {
                    return Response.Fail("Parent office is inactive.",
                        new List<string> { "Please reactivate parent Divisional/Regional office first or save this Area as Inactive." });
                }

                // ✅ Active -> Inactive করতে চাইলে relation থাকলে block
                if (existing != null && existing.IsActive && !model.IsActive)
                {
                    bool hasMap = _repo.HasDistrictThanaMapping(model.AreaOfficeId);
                    bool hasUser = _repo.HasActiveUser(model.AreaOfficeId);

                    if (hasMap || hasUser)
                    {
                        var reasons = new List<string>();
                        if (hasMap) reasons.Add("District/Thana mapping exists under this Area Office.");
                        if (hasUser) reasons.Add("Active user exists under this Area Office.");

                        return Response.Fail("Cannot inactivate this Area Office.", reasons);
                    }
                }

                if (model.AreaOfficeId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.AreaOfficeId = newId;
                    return Response.Ok(model, "Area Office created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok) return Response.Fail("Update failed.", new List<string> { "Database update returned false." });
                    return Response.Ok(model, "Area Office updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save area office.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int areaOfficeId, int currentUserId)
        {
            try
            {
                var existing = _repo.GetById(areaOfficeId);
                if (existing == null)
                    return Response.Fail("Area Office not found.");

                // ✅ relation check (tbl_AreaOfficeWiseDistrictThanaMaster + tbl_Auth_User)
                bool hasMap = _repo.HasDistrictThanaMapping(areaOfficeId);
                bool hasUser = _repo.HasActiveUser(areaOfficeId);

                if (hasMap || hasUser)
                {
                    var reasons = new List<string>();
                    if (hasMap) reasons.Add("District/Thana mapping exists under this Area Office.");
                    if (hasUser) reasons.Add("Active user exists under this Area Office.");
                    return Response.Fail("Cannot inactivate this Area Office.", reasons);
                }

                bool ok = _repo.SoftDelete(areaOfficeId, currentUserId);
                if (!ok) return Response.Fail("Delete failed.");

                return Response.Ok(true, "Area Office inactivated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete area office.", new List<string> { ex.Message });
            }
        }
    }
}
