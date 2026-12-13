using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;


namespace EPROGRAM.BLL.Services.Provider
{
    public class ProviderEnrollmentService : IProviderEnrollmentService
    {
        private readonly ProviderEnrollmentRepository _repo;

        public ProviderEnrollmentService(ProviderEnrollmentRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId)
        {
            try
            {
                var rows = _repo.GetList(
                    programId,
                    thanaId,
                    districtId,
                    divisionId,
                    fromDate,
                    toDate,
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    loginUserId);
                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = rows.Count
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider enrollment list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramWiseUsers(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPermittedDropdowns(int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetPermittedDropdowns(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load permitted filters.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveProviderEnrollment(ProviderMasterUpdateDao model, int currentUserId)
        {
            try
            {
                if (model.ProviderId > 0)
                {
                    bool success = _repo.UpdateProviderEnrollment(model, currentUserId);
                    if (success)
                    {
                        return Response.Ok("Provider enrollment updated successfully.");
                    }
                    else
                    {
                        return Response.Fail("Failed to update provider enrollment.");
                    }
                }
                else
                {
                    int newId = _repo.InsertProviderMaster(model, currentUserId);
                    if (newId > 0)
                    {
                        return Response.Ok(newId, "Provider enrollment created successfully.");
                    }
                    else
                    {
                        return Response.Fail("Failed to create provider enrollment.");
                    }
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save provider enrollment.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL(int loginUserId)
        {
            try
            {
                var list = _repo.GetProgramDDL(loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail(ex.Message);
            }
        }

        public BaseResponse GetAcademicQualificationDDL()
        {
            try
            {
                var list = _repo.GetAcademicQualificationDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail(ex.Message);
            }
        }

        public BaseResponse GetProfessionalQualificationDDL()
        {
            try
            {
                var list = _repo.GetProfessionalQualificationDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail(ex.Message);
            }
        }

        public BaseResponse GetOfficeAreaDDL()
        {
            try
            {
                var list = _repo.GetOfficeAreaDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail(ex.Message);
            }
        }

        public BaseResponse GetGroupTypesByProgram(int programId)
        {
            try
            {
                var list = _repo.GetGroupTypesByProgram(programId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail(ex.Message);
            }
        }

        public BaseResponse GetById(int providerId)
        {
            try
            {
                var data = _repo.GetById(providerId);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider enrollment details.", new List<string> { ex.Message });
            }
        }
    }
}

