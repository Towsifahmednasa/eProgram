using System;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;


namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IProviderEnrollmentService
    {
        BaseResponse GetList(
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
            int? loginUserId);
        BaseResponse GetProgramWiseUsers(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);
        BaseResponse SaveProviderEnrollment(ProviderMasterUpdateDao model, int currentUserId);
        BaseResponse GetProgramDDL(int loginUserId);
        BaseResponse GetAcademicQualificationDDL();
        BaseResponse GetProfessionalQualificationDDL();
        BaseResponse GetOfficeAreaDDL();
        BaseResponse GetGroupTypesByProgram(int programId);
        BaseResponse GetById(int providerId);
    }
}

