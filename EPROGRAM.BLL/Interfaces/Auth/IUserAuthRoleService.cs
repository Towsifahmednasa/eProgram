using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Auth
{
    public interface IUserAuthRoleService
    {
        BaseResponse GetAll();
        BaseResponse GetById(int roleId);
        BaseResponse Save(UserAuthRoleDao model, int currentUserId);
    }
}
