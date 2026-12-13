using EPROGRAM.DAO.Entities.Training;
using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Interfaces.Training
{
    public interface ITrainingInfo
    {
        BaseResponse GetAll(int? loginUserId = null);
        BaseResponse GetByIdWithDetails(int trainingInfoMasterId);

        BaseResponse GetProgramDDL();
        BaseResponse GetTrainingTeamDDL();
        BaseResponse GetCostParticularDDL();
        BaseResponse GetProductDDL();
        BaseResponse GetProviderTrainingList(string? trainingType);
        BaseResponse GetTrainingEntryProgramWiseUserDropdown();
        BaseResponse GetPoFoUserDDL(int? programId);

        BaseResponse Cancel(int trainingInfoMasterId, int currentUserId, string? remarks = null);
        BaseResponse Delete(int trainingInfoMasterId, int currentUserId);
    }
}
