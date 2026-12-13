using System;
using System.Collections.Generic;
using System.Linq;

using EPROGRAM.BLL.Interfaces.Geo;
using EPROGRAM.BLL.Validators.Geo;
using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;

namespace EPROGRAM.BLL.Services.Geo
{
    public class GeoThanaService : IGeoThana
    {
        private readonly GeoThanaRepository _repo;
        private readonly GeoDistrictRepository _distRepo;   // parent: District
        private readonly GeoDivisionRepository _divRepo;    // grand-parent: Division
        private readonly GeoThanaValidator _validator;

        public GeoThanaService(
            GeoThanaRepository repo,
            GeoDistrictRepository distRepo,
            GeoDivisionRepository divRepo)
        {
            _repo = repo;
            _distRepo = distRepo;
            _divRepo = divRepo;
            _validator = new GeoThanaValidator();
        }

        // ==================== GET ALL ====================
        public BaseResponse GetAll()
        {
            try
            {
                List<GeoThanaDao> list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo thanas.",
                    new List<string> { ex.Message });
            }
        }

        //public BaseResponse GetThanaDDL()
        //{
        //    try
        //    {
        //        List<GeoThanaDao> list = _repo.GetThanaDDL();
        //        return Response.Ok(list);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Response.Fail("Failed to load geo thanas (DDL).",
        //            new List<string> { ex.Message });
        //    }
        //}

        public BaseResponse GetByAreaOffice(int areaOfficeId)
        {
            try
            {
                List<GeoThanaDao> list = _repo.GetByAreaOffice(areaOfficeId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo thanas for the selected area office.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== GET BY ID ====================
        public BaseResponse GetById(int thanaId)
        {
            try
            {
                var item = _repo.GetById(thanaId);
                if (item == null)
                    return Response.Fail("Geo Thana not found.");

                item.HasOfficeWiseDistrictThanaMapping = _repo.HasOfficeWiseDistrictThanaMapping(thanaId);

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo thana.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== GET BY DISTRICT ====================
        public BaseResponse GetByDistrict(int districtId)
        {
            try
            {
                var list = _repo.GetByDistrict(districtId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo thanas for the selected district.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== SAVE (INSERT / UPDATE) ====================
        public BaseResponse Save(GeoThanaDao model, int currentUserId)
        {
            try
            {
                // 1?? Parent District check (also derive DivisionId from district)
                if (model.DistrictId <= 0)
                {
                    return Response.Fail("Validation failed.",
                        new List<string> { "District is required." });
                }
                var district = _distRepo.GetById(model.DistrictId);
                if (district == null)
                {
                    return Response.Fail(
                        "Invalid geo district.",
                        new List<string>
                        {
                            "Parent geo district could not be found.",
                            "Save operation is blocked for safety."
                        });
                }

                // model.DivisionId ????? parent district ?? DivisionId ?? ???? match ????
                model.DivisionId = district.DivisionId;
                // 2?? Validate fields (name duplicate, mandatory fields ???????)
                ValidationResult result = _validator.Validate(model);
                if (!result.IsValid)
                {
                    var errors = result.Errors
                                       .Select(e => e.ErrorMessage)
                                       .ToList();

                    return Response.Fail("Validation failed.", errors);
                }

                // 3?? Grand-parent Division check (optional but safe)
                var division = _divRepo.GetById(district.DivisionId);
                if (division == null)
                {
                    return Response.Fail(
                        "Invalid geo division.",
                        new List<string>
                        {
                            "Parent geo division could not be found.",
                            "Save operation is blocked for safety."
                        });
                }

                // Parent division/district inactive ????? child Active ??? ???? ??
                if (model.IsActive)
                {
                    var errors = new List<string>();

                    if (!division.IsActive)
                        errors.Add("The parent geo division is inactive.");

                    if (!district.IsActive)
                        errors.Add("The parent geo district is inactive.");

                    if (errors.Any())
                    {
                        errors.Add("Active thanas are not allowed under an inactive division/district.");
                        errors.Add("Please reactivate the parent division/district first, or save this thana as inactive.");

                        return Response.Fail(
                            "Operation blocked. Parent geo division/district is inactive.",
                            errors);
                    }
                }

                // Block inactivation if OfficeWiseDistrictThana mapping exists
                if (model.ThanaId > 0)
                {
                    var existing = _repo.GetById(model.ThanaId);
                    if (existing != null && existing.IsActive && !model.IsActive)
                    {
                        bool hasMapping = _repo.HasOfficeWiseDistrictThanaMapping(model.ThanaId);
                        if (hasMapping)
                        {
                            return Response.Fail(
                                "Cannot inactivate this geo thana.",
                                new List<string>
                                {
                                    "Office Wise District Thana mapping exists under this thana."
                                });
                        }
                    }
                }

                // 4?? Insert or Update
                if (model.ThanaId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.ThanaId = newId;

                    return Response.Ok(model, "Geo Thana created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);

                    if (!ok)
                        return Response.Fail("Update failed.");

                    return Response.Ok(model, "Geo Thana updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save geo thana.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== DELETE / INACTIVATE ====================
        public BaseResponse Delete(int thanaId, int currentUserId)
        {
            try
            {
                var thana = _repo.GetById(thanaId);
                if (thana == null)
                    return Response.Fail("Geo Thana not found.");
                var district = _distRepo.GetById(thana.DistrictId);
                if (district == null)
                {
                    return Response.Fail(
                        "Invalid geo district.",
                        new List<string>
                        {
                            "Parent geo district could not be found.",
                            "Delete operation is blocked for safety."
                        });
                }

                var division = _divRepo.GetById(district.DivisionId);
                if (division == null)
                {
                    return Response.Fail(
                        "Invalid geo division.",
                        new List<string>
                        {
                            "Parent geo division could not be found.",
                            "Delete operation is blocked for safety."
                        });
                }

                if (!division.IsActive || !district.IsActive)
                {
                    var errors = new List<string>
                    {
                        "The parent geo division/district is inactive.",
                        "Edit or delete operations are locked while the parent is inactive.",
                        "Please activate the parent division/district first if you need to change this thana."
                    };

                    return Response.Fail(
                        "Operation blocked. Parent geo division/district is inactive.",
                        errors);
                }

                bool hasMapping = _repo.HasOfficeWiseDistrictThanaMapping(thanaId);
                if (hasMapping)
                {
                    return Response.Fail(
                        "Cannot inactivate this geo thana.",
                        new List<string> { "Office Wise District Thana mapping exists under this thana." });
                }

                // 3?? Parent active ? normal soft delete
                bool ok = _repo.SoftDelete(thanaId, currentUserId);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "Geo Thana inactivated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to delete geo thana.",
                    new List<string> { ex.Message });
            }
        }
    }
}
