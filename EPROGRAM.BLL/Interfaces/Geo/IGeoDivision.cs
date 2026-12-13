using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Geo
{
    public interface IGeoDivision
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse Save(GeoDivisionDao model, int currentUserId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
