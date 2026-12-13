using EPROGRAM.DAO.Entities.EventManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.EventManagement
{
    public interface IEventService
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse Save(EventDao model, int currentUserId);
    }
}
