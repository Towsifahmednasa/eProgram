using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramManagement
{
    public interface IProviderGroupService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int id);
        BaseResponse Save(ProviderGroupDao model, int currentUserId);
        BaseResponse SoftDelete(int id, int currentUserId); // legacy optional
        BaseResponse Delete(int id, int currentUserId);     // NEW smart delete
    }
}
