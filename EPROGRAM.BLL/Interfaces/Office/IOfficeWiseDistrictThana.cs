using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Office
{
    public interface IOfficeWiseDistrictThana
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int masterId);
        BaseResponse GetByAreaOffice(int areaOfficeId);
        BaseResponse SaveWithDetails(AreaOfficeWiseDistrictThanaMasterDao model, int currentUserId);
        BaseResponse SoftDelete(int masterId, int currentUserId);
    }
}
