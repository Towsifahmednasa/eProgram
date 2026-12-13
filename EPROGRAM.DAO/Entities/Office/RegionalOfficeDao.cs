using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Office
{
    namespace EPROGRAM.DAO.Entities.Office
    {
        public class RegionalOfficeDao
        {
            public int RegionalOfficeId { get; set; }
            public int DivisionalOfficeId { get; set; }
            public string DivisionalOfficeName { get; set; } = "";
            public string RegionalOfficeName { get; set; } = "";
            public bool IsActive { get; set; }

            public bool DivisionalIsActive { get; set; }   // parent status flag

            // ✅ NEW: child info (Area অফিস)
            public bool HasAnyArea { get; set; }
            public bool HasActiveArea { get; set; }

            public int? EntryBy { get; set; }
            public DateTime EntryDateTime { get; set; }
            public int? UpdateBy { get; set; }
            public DateTime? UpdateDateTime { get; set; }
        }
    }



}
