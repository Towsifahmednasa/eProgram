using System;

namespace EPROGRAM.DAO.Entities.ProviderTracking
{
    public class ProviderTrackingDao
    {
        public int TrackingId { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string LatValue { get; set; } = string.Empty;
        public string LongValue { get; set; } = string.Empty;
        public string LatLong { get; set; } = string.Empty;
        public string? AddressName { get; set; }
        public string? Time { get; set; }
        public DateTime? TrackDate { get; set; }
        public DateTime? ServerDate { get; set; }
        public int ProviderId { get; set; }
        public string? ProviderName { get; set; }
        public string? ProviderCode { get; set; }
        public string? MobileNo { get; set; }
        public string? SetName { get; set; }
        public string? ProgramName { get; set; }
    }
}
