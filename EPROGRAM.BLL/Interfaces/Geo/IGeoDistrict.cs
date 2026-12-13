using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Geo
{
    public interface IGeoDistrict
    {
        BaseResponse GetAll();
        BaseResponse GetById(int id);
        BaseResponse GetByDivision(int divisionId);
        BaseResponse Save(GeoDistrictDao model, int currentUserId);
        BaseResponse Delete(int id, int currentUserId);
    }
}
