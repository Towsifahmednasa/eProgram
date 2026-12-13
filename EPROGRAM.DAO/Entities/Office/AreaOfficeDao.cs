using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Office
{
    public class AreaOfficeDao
    {
        public int AreaOfficeId { get; set; }
        public int RegionalOfficeId { get; set; }
        public int DivisionalOfficeId { get; set; }

        public string? DivisionalOfficeName { get; set; }
        public string? RegionalOfficeName { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        // ✅ NEW FLAGS (List page icon logic)
        public bool DivisionalIsActive { get; set; }
        public bool RegionalIsActive { get; set; }
        public bool HasDistrictThanaMapping { get; set; }
        public bool HasActiveUser { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

}
