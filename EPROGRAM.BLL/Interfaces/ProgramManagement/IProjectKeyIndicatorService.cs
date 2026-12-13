using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramManagement
{
    public interface IProjectKeyIndicatorService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int id);
        BaseResponse Save(ProjectKeyIndicatorDao model, int currentUserId);
    }
}
