using System;

namespace EPROGRAM.DAO.Entities.EventManagement
{
    public class EventDao
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
