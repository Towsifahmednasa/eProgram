using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Geo
{
    public class GeoThanaDao
    {

        public int ThanaId { get; set; }
        public string ThanaName { get; set; } = "";

        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = "";
        public int DistrictId { get; set; }
        public string DistrictName { get; set; } = "";

        public bool IsActive { get; set; }
        public bool DistrictIsActive { get; set; }
        public bool DivisionIsActive { get; set; }
        public bool? IsCityCorporation { get; set; }
        public bool? IsPourosova { get; set; }
        public bool? IsGeneralThana { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public bool? IsMigrateData { get; set; }

        public bool HasOfficeWiseDistrictThanaMapping { get; set; }
    }
}
