using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramManagement
{
    public interface IDonorService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int donorId);
        BaseResponse Save(DonorDao model, int currentUserId);
        BaseResponse SoftDelete(int donorId, int currentUserId);
    }
}
