using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Geo
{
    public class GeoDivisionDao
    {
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public bool? IsMigrateData { get; set; }

        public bool HasChild { get; set; }
        public bool HasActiveChild { get; set; }
    }
}
