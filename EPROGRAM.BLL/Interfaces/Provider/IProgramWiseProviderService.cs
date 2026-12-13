using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Provider
{
    public interface IProgramWiseProviderService
    {
        BaseResponse GetAll();
        BaseResponse GetByIdWithProviders(int id);
        BaseResponse GetByProgramIdWithProviders(int programId);
        BaseResponse SaveWithProviders(DAO.Entities.Provider.ProgramWiseProviderMasterDao model, int currentUserId);
    }
}
