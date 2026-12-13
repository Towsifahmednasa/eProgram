using System;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class ProviderGroupDescriptionDao
    {
        public int ProviderGroupDescriptionId { get; set; }
        public string ProviderGroupDescriptionName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string? DescriptionCode { get; set; }
        public string? GroupType { get; set; }
        public bool IsActive { get; set; }

        public bool HasProgram { get; set; }
        public bool HasActiveProgram { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
