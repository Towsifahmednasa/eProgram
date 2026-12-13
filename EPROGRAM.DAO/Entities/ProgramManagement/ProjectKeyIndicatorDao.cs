using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class ProjectKeyIndicatorDao
    {
        public int ProjectKeyIndicatorId { get; set; }
        public string IndicatorName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string? IndicatorCode { get; set; }

        public bool IsActive { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        public bool HasProgram { get; set; }
        public bool HasActiveProgram { get; set; }
    }
}
