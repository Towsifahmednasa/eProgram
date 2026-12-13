using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Office
{
    public interface IDivisionalOfficeService
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse Save(DivisionalOfficeDao model, int currentUserId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
