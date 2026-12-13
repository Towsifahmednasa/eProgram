using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Geo
{
    public interface IGeoThana
    {
        BaseResponse GetAll();
        //BaseResponse GetThanaDDL();
        BaseResponse GetByAreaOffice(int areaOfficeId);
        BaseResponse GetById(int id);
        BaseResponse GetByDistrict(int districtId);
        BaseResponse Save(GeoThanaDao model, int currentUserId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
