using System;
using System.Collections.Generic;
using System.Linq;                     // Any / Select

using EPROGRAM.BLL.Interfaces.Geo;
using EPROGRAM.BLL.Validators.Geo;
using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.Shared.Responses;
using FluentValidation;
using FluentValidation.Results;

namespace EPROGRAM.BLL.Services.Geo
{
    public class GeoDivionService : IGeoDivision
    {
        private readonly GeoDivisionRepository _repo;
        private readonly GeoDivisionValidator _validator;

        public GeoDivionService(GeoDivisionRepository repo)
        {
            _repo = repo;
            _validator = new GeoDivisionValidator(_repo);   // duplicate check etc.
        }

        // ==================== GET ALL ====================
        public BaseResponse GetAll()
        {
            try
            {
                List<GeoDivisionDao> list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo divisions.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== GET BY ID ====================
        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Geo Division not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load geo division.",
                    new List<string> { ex.Message });
            }
        }
        
        // ==================== SAVE (INSERT / UPDATE) ====================
        public BaseResponse Save(GeoDivisionDao model, int currentUserId)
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

                // 🔹 Insert or Update
                if (model.DivisionId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.DivisionId = newId;

                    return Response.Ok(model, "Geo Division created successfully.");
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

                    return Response.Ok(model, "Geo Division updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save geo division.",
                    new List<string> { ex.Message });
            }
        }

        // ==================== DELETE / INACTIVATE ====================
        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                var division = _repo.GetById(id);
                if (division == null)
                    return Response.Fail("Geo Division not found.");

                //  Active child exists → BLOCK
                if (division.HasActiveChild)
                {
                    return Response.Fail(
                        "Cannot delete or inactivate this geo division because active districts exist under it."
                    );
                }

                //  Child exists (all inactive) → SOFT DELETE
                if (division.HasChild)
                {
                    bool softOk = _repo.SoftDelete(id, currentUserId);
                    if (!softOk)
                        return Response.Fail("Geo division could not be inactivated.");

                    return Response.Ok(true,
                        "Geo division inactivated successfully because child districts exist.");
                }

                //  No child → HARD DELETE
                bool hardOk = _repo.HardDelete(id);
                if (!hardOk)
                    return Response.Fail("Geo division could not be deleted.");

                return Response.Ok(true,
                    "Geo division deleted permanently (no child districts found).");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to process delete.",
                    new List<string> { ex.Message });
            }
        }

    }
}
