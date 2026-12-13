using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.DAL.Repositories.ChecklistResponse;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.CheckList
{
    public class POWiseQASummaryService : IPOWiseQASummaryService
    {
        private readonly POWiseQASummaryRepository _repo;

        public POWiseQASummaryService(POWiseQASummaryRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetSetDDL(int? programId)
        {
            try
            {
                var rows = _repo.GetSetDDL(programId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load set dropdown.",
                    new List<string> { ex.Message });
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
                return Response.Fail("Failed to load users.", new List<string> { ex.Message });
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
                return Response.Fail("Failed to load permitted dropdowns.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPivotReport(
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? programId,
            int? setId,
            int? userId,
            int? sessionUserId,
            int pageNo,
            int pageSize,
            bool isExport,
            string? searchText)
        {
            try
            {
                var rows = _repo.GetPivotRows(
                    fromDate,
                    toDate,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    programId,
                    setId,
                    userId,
                    sessionUserId,
                    pageNo,
                    pageSize,
                    isExport,
                    searchText);

                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load PO Wise QA Summary report.",
                    new List<string> { ex.Message });
            }
        }
    }
}
