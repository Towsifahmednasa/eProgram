using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Training
{
    public interface ITrainingTeamService
    {
        BaseResponse GetAll();
        BaseResponse GetByIdWithMembers(int id);
        BaseResponse SaveWithMembers(DAO.Entities.Training.TrainingTeamMasterDao model, int currentUserId);
        BaseResponse GetEmployeeLookup();
    }
}
