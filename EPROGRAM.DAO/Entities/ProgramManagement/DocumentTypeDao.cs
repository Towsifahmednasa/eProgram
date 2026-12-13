using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class DocumentTypeDao
    {
        public int DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = string.Empty;
        public string? DocumentTypeCode { get; set; }
        public bool IsActive { get; set; }

        public bool HasProgram { get; set; }
        public bool HasActiveProgram { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
