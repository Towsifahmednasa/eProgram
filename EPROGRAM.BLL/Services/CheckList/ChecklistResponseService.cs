using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.DAL.Repositories.ChecklistResponse;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.CheckList
{
    public class ChecklistResponseService : IChecklistResponseService
    {
        private readonly ChecklistResponseRepository _repo;

        public ChecklistResponseService(ChecklistResponseRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetProviderList(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId, int ? sessionUserId)
        {
            try
            {
                var list = _repo.GetProviderList(
                    fromDate,
                    toDate,
                    programId,
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId, sessionUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider list.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetSubmissionWithAnswers(int? submissionId)
        {
            try
            {
                var list = _repo.GetSubmissionWithAnswers(submissionId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist submission details.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                var list = _repo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                var list = _repo.GetProgramDDL(loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPermittedDropdowns(int? loginUserId)
        {
            try
            {
                return Response.Ok(new ProviderMasterRepository().GetPermittedDropdowns(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load permitted filters.",
                    new List<string> { ex.Message });
            }
        }
    }
}
