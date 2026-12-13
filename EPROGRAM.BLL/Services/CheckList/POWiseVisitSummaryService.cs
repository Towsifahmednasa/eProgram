using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.DAL.Repositories.ChecklistResponse;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.CheckList
{
    public class POWiseVisitSummaryService : IPOWiseVisitSummaryService
    {
        private readonly POWiseVisitSummaryRepository _repo;

        public POWiseVisitSummaryService(POWiseVisitSummaryRepository repo)
        {
            _repo = repo;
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

        public BaseResponse GetProgramWiseUsers(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                return Response.Ok(new ProviderMasterRepository().GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetVisitSummary(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            try
            {
                var rows = _repo.GetVisitSummary(
                    fromDate,
                    toDate,
                    programId,
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load PO wise visit summary report.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProviderPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            try
            {
                var rows = _repo.GetProviderPopupList(
                    programShortName,
                    poCode,
                    fromDate,
                    toDate,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load provider popup data.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProviderVisitedPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            try
            {
                var rows = _repo.GetProviderVisitedPopupList(
                    programShortName,
                    poCode,
                    fromDate,
                    toDate,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load provider visited popup data.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetVisitPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            try
            {
                var rows = _repo.GetVisitPopupList(
                    programShortName,
                    poCode,
                    fromDate,
                    toDate,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load visit popup data.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetRepeatedVisitPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            try
            {
                var rows = _repo.GetRepeatedVisitPopupList(
                    programShortName,
                    poCode,
                    fromDate,
                    toDate,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load repeated visit popup data.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetNonVisitedPopupList(
            string programShortName,
            string poCode,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId)
        {
            try
            {
                var rows = _repo.GetNonVisitedPopupList(
                    programShortName,
                    poCode,
                    fromDate,
                    toDate,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    sessionUserId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Failed to load non visited popup data.",
                    new List<string> { ex.Message });
            }
        }
    }
}

