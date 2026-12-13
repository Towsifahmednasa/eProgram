using System.Collections.Generic;
using EPROGRAM.DAO.Entities.GMPMonthlySummaryUpload;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.GMPMonthlySummaryUpload
{
    public interface IGMPMonthlySummaryUploadService
    {
        BaseResponse GetList();
        BaseResponse SaveExcelUpload(List<GMPMonthlySummaryUploadRowDao> rows, int? userId);
    }
}
