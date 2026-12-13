using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Office
{
    public class DivisionalOfficeDao
    {
        public int DivisionalOfficeId { get; set; }
        public string DivisionalOfficeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        // ✅ Flags used by UI + rules
        public bool HasChildRegional { get; set; }        // any regional exists (active/inactive)
        public bool HasActiveRegional { get; set; }       // any active regional exists
    }
}
