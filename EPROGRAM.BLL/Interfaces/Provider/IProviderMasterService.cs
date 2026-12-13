using System.Collections.Generic;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IProviderMasterService
    {
        BaseResponse GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null,
            System.DateTime? approvalFromDate = null,
            System.DateTime? approvalToDate = null
        );

        BaseResponse SaveExcelUpload(
            List<ProviderUploadRowDao> rows,
            int currentUserId
        );

        BaseResponse GetById(int providerId);
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId);
        BaseResponse GetPermittedDropdowns(int? loginUserId);
        BaseResponse GetThanaDDL();
        BaseResponse GetDoctorTypeDDL();

        BaseResponse UpdateProviderMaster(
            ProviderMasterUpdateDao model,
            int currentUserId
        );

        BaseResponse UpdateExcelUpload(
            List<ProviderUploadRowDao> rows,
            int currentUserId
        );
    }
}
