using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Geo
{
    public class GeoDistrictDao
    {
        public int DistrictId { get; set; }
        public string DistrictName { get; set; } = "";
        public bool IsActive { get; set; }
        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public bool? IsMigrateData { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = "";

        public bool DivisionIsActive { get; set; }  // 🔹 parent status flag

        public bool HasChildThana { get; set; }
        public bool HasActiveThana { get; set; }

    }
}
