using System;

namespace EPROGRAM.DAO.Entities.UserTracking
{
    public class UserTrackingDao
    {
        public int TrackingId { get; set; }
        public int UserId { get; set; }
        public string LatValue { get; set; } = string.Empty;
        public string LongValue { get; set; } = string.Empty;
        public string LatLong { get; set; } = string.Empty;
        public string? AddressName { get; set; }
        public string? Time { get; set; }
        public DateTime? TrackDate { get; set; }
        public DateTime? ServerDate { get; set; }
    }
}
