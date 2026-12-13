using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Office
{
    
    /// <summary>
    /// Header / Master record: One row per Area Office + Geo Division.
    /// </summary>
    public class AreaOfficeWiseDistrictThanaMasterDao
    {
        public int AreaOfficeWiseDistrictThanaMasterId { get; set; }

        public int DivisionalOfficeId { get; set; }
        public int RegionalOfficeId { get; set; }
        public int AreaOfficeId { get; set; }
        public string? DivisionalOfficeName { get; set; }
        public string? RegionalOfficeName { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int GeoDivisionId { get; set; }
        public string DivisionName { get; set; } = "";
        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        // ✅ TOTAL THANA COUNT (for list page)
        public int ThanaCount { get; set; } = 0;
        // Child rows (district / thana mapping)
        public List<AreaOfficeWiseDistrictThanaDetailDao> Details { get; set; }
            = new List<AreaOfficeWiseDistrictThanaDetailDao>();
    }

    /// <summary>
    /// Detail rows: each row = one District or one Thana mapping.
    /// </summary>
    public class AreaOfficeWiseDistrictThanaDetailDao
    {
        public int AreaOfficeWiseDistrictThanaDetailId { get; set; }
        public int AreaOfficeWiseDistrictThanaMasterId { get; set; }

        public int? DivisionId { get; set; }
        public string DivisionName { get; set; } = "";
        public int? DistrictId { get; set; }   // only district selected
        public string DistrictName { get; set; } = "";
        public int? ThanaId { get; set; }   // or thana selected
        public string ThanaName { get; set; } = "";
    }
}
