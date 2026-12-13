using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.DAL.Repositories.ChecklistResponse;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.CheckList
{
    public class ChecklistResponseReportService : IChecklistResponseReportService
    {
        private readonly ChecklistResponseReportRepository _repo;

        public ChecklistResponseReportService(ChecklistResponseReportRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetReportList(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? setId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? userId,
            string? visitType = null)
        {
            try
            {
                var list = _repo.GetReportList(
                    fromDate,
                    toDate,
                    programId,
                    setId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    userId,
                    visitType);

                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load checklist response report.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramProviderReportDDL()
        {
            try
            {
                var list = _repo.GetProgramProviderReportDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program dropdown.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetUserProviderReportDDL()
        {
            try
            {
                var list = _repo.GetUserProviderReportDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user dropdown.", new List<string> { ex.Message });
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
                return Response.Fail(
                    "Failed to load permitted filters.",
                    new List<string> { ex.Message });
            }
        }
    }
}
