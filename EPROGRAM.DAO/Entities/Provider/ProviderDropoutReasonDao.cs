using System;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderDropoutReasonDao
    {
        public int DropoutReasonId { get; set; }
        public string DropoutReasonName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedAt { get; set; }
        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int LinkedRequestCount { get; set; }
        public bool HasLinkedRequests { get; set; }
    }
}
