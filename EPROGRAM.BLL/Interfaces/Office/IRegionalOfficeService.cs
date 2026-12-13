using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.Office.EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Office
{
    public interface IRegionalOfficeService
    {
        // List page
        BaseResponse GetAll();

        // Edit page (single row)
        BaseResponse GetById(int regionalOfficeId);

        // For cascading dropdown: all regionals under one divisional
        BaseResponse GetByDivisional(int divisionalOfficeId);

        // Insert / Update (id = 0 -> insert, >0 -> update)
        BaseResponse Save(RegionalOfficeDao model, int currentUserId);

        // Soft delete (inactivate)
        BaseResponse Delete(int regionalOfficeId, int currentUserId);
    }
}
