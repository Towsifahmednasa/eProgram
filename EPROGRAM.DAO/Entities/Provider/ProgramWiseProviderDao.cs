using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProgramWiseProviderMasterDao
    {
        public int ProgramWiseProviderMasterId { get; set; }
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public int? EntryBy { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public int ProviderCount { get; set; }
        public List<ProgramWiseProviderDetailDao> Providers { get; set; } = new();
    }

    public class ProgramWiseProviderDetailDao
    {
        public int ProgramWiseProviderDetailId { get; set; }
        public int ProgramWiseProviderMasterId { get; set; }
        public int ProviderId { get; set; }
        public string? ProviderCode { get; set; }
        public string? ProviderName { get; set; }
        public string? MobileNo { get; set; }
    }
}
