using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramManagement
{
    public interface IProgramService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetByIdWithMappings(int projectId);
        BaseResponse SaveWithMappings(ProgramDao model, int currentUserId);
        BaseResponse SoftDelete(int projectId, int currentUserId);
    }
}
