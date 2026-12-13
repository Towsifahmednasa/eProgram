using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Checklist
{
    public interface IPOWiseVisitSummaryService
    {
        BaseResponse GetPermittedDropdowns(int? loginUserId);
        BaseResponse GetProgramWiseUsers(int? programId, int? areaOfficeId, int? loginUserId);

        BaseResponse GetVisitSummary(
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId);

        BaseResponse GetProviderPopupList(
            string programShortName,
            string poCode,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId);

        BaseResponse GetProviderVisitedPopupList(
            string programShortName,
            string poCode,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId);

        BaseResponse GetVisitPopupList(
            string programShortName,
            string poCode,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId);

        BaseResponse GetRepeatedVisitPopupList(
            string programShortName,
            string poCode,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId);

        BaseResponse GetNonVisitedPopupList(
            string programShortName,
            string poCode,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? sessionUserId);
    }
}

