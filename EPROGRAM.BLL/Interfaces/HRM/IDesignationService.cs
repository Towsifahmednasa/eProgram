
using EPROGRAM.DAO.Entities.HRM;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.HRM
{
    public interface IDesignationService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetById(int id);
        BaseResponse Save(DesignationDao model, int currentUserId);
        BaseResponse SoftDelete(int id, int currentUserId); // optional legacy
        BaseResponse Delete(int id, int currentUserId);     // NEW: smart delete
    }
}
