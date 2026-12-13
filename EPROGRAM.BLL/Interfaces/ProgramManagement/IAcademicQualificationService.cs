using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramManagement
{
    public interface IAcademicQualificationService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int id);
        BaseResponse GetLinkageStatus(int id);
        BaseResponse Save(AcademicQualificationDao model, int currentUserId);
        BaseResponse SoftDelete(int id, int currentUserId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
