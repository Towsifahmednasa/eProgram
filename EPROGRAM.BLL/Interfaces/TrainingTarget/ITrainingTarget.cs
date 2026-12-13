using EPROGRAM.DAO.Entities.TrainingTarget;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.TrainingTarget
{
    public interface ITrainingTarget
    {
        BaseResponse GetFinancialYearDDL();
        BaseResponse GetProgramDDL(int? loginUserId);
        BaseResponse GetAreaOfficeDDL();
        BaseResponse GetAll();
        BaseResponse GetByIdWithDetails(int trainingTargetMasterId);
        BaseResponse SaveWithDetails(TrainingTargetDao model, int currentUserId);
        BaseResponse Delete(int trainingTargetMasterId, int currentUserId);
    }
}
