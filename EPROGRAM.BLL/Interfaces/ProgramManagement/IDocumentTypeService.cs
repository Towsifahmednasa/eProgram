using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProgramManagement
{
    public interface IDocumentTypeService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int documentTypeId);
        BaseResponse Save(DocumentTypeDao model, int currentUserId);
    }
}
