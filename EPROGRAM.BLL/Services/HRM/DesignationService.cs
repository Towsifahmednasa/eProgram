using EPROGRAM.BLL.Interfaces.HRM;
using EPROGRAM.BLL.Validators.HRM;
using EPROGRAM.DAL.Repositories.HRM;
using EPROGRAM.DAO.Entities.HRM;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.HRM
{
    public class DesignationService : IDesignationService
    {
        private readonly DesignationRepository _repo;

        public DesignationService(DesignationRepository repo)
        {
            _repo = repo;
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
                return Response.Fail("Failed to load designation list.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Designation not found.");
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load designation.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(DesignationDao model, int currentUserId)
        {
            try
            {
                // Validate (includes duplicate name)
                var validator = new DesignationValidator(_repo);
                var vr = validator.Validate(model);

                if (!vr.IsValid)
                {
                    var errors = vr.Errors
                                   .Select(e => e.ErrorMessage)
                                   .ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.DesignationId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.DesignationId = newId;
                }
                else
                {
                    // Guard: Active → Inactive is NOT allowed if any active users are linked
                    var current = _repo.GetById(model.DesignationId);
                    if (current == null)
                        return Response.Fail("Designation not found.");

                    bool goingInactive = current.IsActive && !model.IsActive;
                    if (goingInactive && current.HasActiveUser)
                    {
                        return Response.Fail(
                            "Cannot inactivate this designation while active users are linked.",
                            new List<string>
                            {
                                "Please reassign or inactivate all users under this designation first."
                            });
                    }

                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok) return Response.Fail("Update failed.");
                }

                string msg = isNew ? "Designation created successfully."
                                   : "Designation updated successfully.";
                return Response.Ok(model, msg);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save designation.",
                    new List<string> { ex.Message });
            }
        }

        // Keep for backward compatibility if something still calls SoftDelete directly.
        public BaseResponse SoftDelete(int id, int currentUserId)
        {
            try
            {
                bool ok = _repo.SoftDelete(id, currentUserId);
                if (!ok) return Response.Fail("Delete failed.");
                return Response.Ok(true, "Designation inactivated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete designation.",
                    new List<string> { ex.Message });
            }
        }

        // NEW: Divisional-style smart delete (HARD / SOFT / BLOCK)
        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Designation not found.");

                var (ok, mode, message) = _repo.DeleteSmart(id, currentUserId);

                if (!ok) return Response.Fail(message);

                // Optional: include the mode in Success payload for the UI if you want to style differently
                return Response.Ok(new { Mode = mode }, message);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete designation.",
                    new List<string> { ex.Message });
            }
        }
    }
}
