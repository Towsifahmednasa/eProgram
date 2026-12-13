using System;

namespace EPROGRAM.DAO.Entities.ProviderLocationTracking
{
    public class ProviderLocationTrackingDao
    {
        public int TrackingId { get; set; }
        public int ProviderId { get; set; }
        public string? ProviderName { get; set; }
        public string? ProviderCode { get; set; }
        public string? MobileNo { get; set; }
        public string LatValue { get; set; } = string.Empty;
        public string LongValue { get; set; } = string.Empty;
        public string LatLong { get; set; } = string.Empty;
        public string? AddressName { get; set; }
        public int? ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public string? DivisionName { get; set; }
        public string? DistrictName { get; set; }
        public string? ThanaName { get; set; }
    }
}
