using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProgramManagement
{
    public class ProjectKeyIndicatorService : IProjectKeyIndicatorService
    {
        private readonly ProjectKeyIndicatorRepository _repo;
        private readonly ProjectKeyIndicatorValidator _validator;

        public ProjectKeyIndicatorService(ProjectKeyIndicatorRepository repo)
        {
            _repo = repo;
            _validator = new ProjectKeyIndicatorValidator(_repo);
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
                return Response.Fail("Failed to load indicators.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Project key indicator not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load indicator.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(ProjectKeyIndicatorDao model, int currentUserId)
        {
            try
            {
                var validation = _validator.Validate(model);
                if (!validation.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var err in validation.Errors)
                        errors.Add(err.ErrorMessage);

                    return Response.Fail("Validation failed.", errors);
                }

                if (model.ProjectKeyIndicatorId == 0)
                {
                    model.EntryBy = currentUserId;
                    model.IsActive = model.IsActive; // keep as sent
                    int newId = _repo.Insert(model);
                    model.ProjectKeyIndicatorId = newId;
                    return Response.Ok(model, "Project key indicator created successfully.");
                }
                else
                {
                    // Block inactivation when active programs are linked
                    if (model.IsActive == false)
                    {
                        if (_repo.HasActiveProgram(model.ProjectKeyIndicatorId))
                        {
                            return Response.Fail(
                                "Cannot inactivate: active programs are linked to this indicator.",
                                new List<string> { "Active programs exist under this indicator." }
                            );
                        }
                    }

                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok)
                        return Response.Fail("Update failed.");

                    return Response.Ok(model, "Project key indicator updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save indicator.",
                    new List<string> { ex.Message });
            }
        }

    }
}
