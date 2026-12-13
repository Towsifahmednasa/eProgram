using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.HRM
{
    public class DesignationDao
    {
        public int DesignationId { get; set; }
        public string DesignationName { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public bool HasUser { get; set; }
        public bool HasActiveUser { get; set; }
    }
}
