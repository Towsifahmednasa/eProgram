using EPROGRAM.BLL.Interfaces.Auth;
using EPROGRAM.BLL.Validators.Auth;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.Auth
{
    public class UserAuthRoleService : IUserAuthRoleService
    {
        private readonly UserAuthRoleRepository _repo;
        private readonly UserAuthRoleValidator _validator;

        public UserAuthRoleService(UserAuthRoleRepository repo)
        {
            _repo = repo;
            _validator = new UserAuthRoleValidator(_repo);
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
                return Response.Fail("Failed to load roles.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int roleId)
        {
            try
            {
                var data = _repo.GetById(roleId);
                if (data == null)
                    return Response.Fail("Role not found.");

                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load role.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(UserAuthRoleDao model, int currentUserId)
        {
            try
            {
                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors.Select(e => e.ErrorMessage).ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                if (model.RoleId == 0)
                {
                    model.IsSystem = false;
                    model.IsActive = true;
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model, currentUserId);
                    if (newId <= 0)
                        return Response.Fail("Role create failed.");

                    model.RoleId = newId;
                    return Response.Ok(model, "Role created successfully.");
                }
                else
                {
                    var existing = _repo.GetById(model.RoleId);
                    if (existing == null)
                        return Response.Fail("Role not found.");

                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model, currentUserId);
                    if (!ok)
                        return Response.Fail("Role update failed.");

                    return Response.Ok(model, "Role updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save role.", new List<string> { ex.Message });
            }
        }
    }
}
