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
    public class GeoDistrictService : IGeoDistrict
    {
        private readonly GeoDistrictRepository _repo;
        private readonly GeoDivisionRepository _divRepo;   // 🔹 parent (Geo Division)
        private readonly GeoDistrictValidator _validator;

        public GeoDistrictService(
            GeoDistrictRepository repo,
            GeoDivisionRepository divRepo)
        {
            _repo = repo;
            _divRepo = divRepo;
            _validator = new GeoDistrictValidator();
        }

        // ==================== GET ALL ====================
        public BaseResponse GetAll()
        {
            try
            {
                List<GeoDistrictDao> list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo districts.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== GET BY ID ====================
        public BaseResponse GetById(int districtId)
        {
            try
            {
                var item = _repo.GetById(districtId);
                if (item == null)
                    return Response.Fail("Geo District not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo district.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== GET BY DIVISION ====================
        public BaseResponse GetByDivision(int divisionId)
        {
            try
            {
                var list = _repo.GetByDivision(divisionId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo districts for the selected division.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== SAVE (INSERT / UPDATE) ====================
        public BaseResponse Save(GeoDistrictDao model, int currentUserId)
        {
            try
            {
                // 1️⃣ Validate fields
                ValidationResult result = _validator.Validate(model);
                if (!result.IsValid)
                {
                    var errors = result.Errors
                                       .Select(e => e.ErrorMessage)
                                       .ToList();

                    return Response.Fail("Validation failed.", errors);
                }

                // 2️⃣ Check parent Geo Division status
                var parent = _divRepo.GetById(model.DivisionId);
                if (parent == null)
                {
                    return Response.Fail(
                        "Invalid geo division.",
                        new List<string>
                        {
                            "Parent geo division could not be found.",
                            "Save operation is blocked for safety."
                        });
                }

                if (!parent.IsActive && model.IsActive)
                {
                    // trying to keep district active while parent division is inactive
                    var errors = new List<string>
                    {
                        "The parent geo division is inactive.",
                        "Active districts are not allowed under an inactive division.",
                        "Please reactivate the geo division first, or save this district as inactive."
                    };

                    return Response.Fail(
                        "Operation blocked. Parent geo division is inactive.",
                        errors);
                }

                // 3️⃣ Insert or Update
                if (model.DistrictId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.DistrictId = newId;

                    return Response.Ok(model, "Geo District created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);

                    if (!ok)
                        return Response.Fail("Update failed.");

                    return Response.Ok(model, "Geo District updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save geo district.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== DELETE / INACTIVATE ====================
        public BaseResponse Delete(int districtId, int currentUserId)
        {
            try
            {
                // 1️⃣ Get district first
                var district = _repo.GetById(districtId);
                if (district == null)
                    return Response.Fail("Geo District not found.");

                // 2️⃣ Check parent division status
                var parent = _divRepo.GetById(district.DivisionId);
                if (parent == null)
                {
                    return Response.Fail(
                        "Invalid geo division.",
                        new List<string>
                        {
                            "Parent geo division could not be found.",
                            "Delete operation is blocked for safety."
                        });
                }

                if (!parent.IsActive)
                {
                    var errors = new List<string>
                    {
                        "The parent geo division is inactive.",
                        "Edit or delete operations are locked while the geo division is inactive.",
                        "Please activate the geo division first if you need to change this district."
                    };

                    return Response.Fail(
                        "Operation blocked. Parent geo division is inactive.",
                        errors);
                }

                // 3️⃣ Parent is active → normal soft delete
                bool ok = _repo.SoftDelete(districtId, currentUserId);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "Geo District inactivated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to delete geo district.",
                    new List<string> { ex.Message });
            }
        }
    }
}
