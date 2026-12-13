using System;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class ProfessionalQualificationDao
    {
        public int QualificationId { get; set; }
        public string QualificationName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedAt { get; set; }
        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
