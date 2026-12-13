using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class UserWiseProviderAssignMasterDao
    {
        public int UserWiseProviderAssignMasterId { get; set; }
        public int UserId { get; set; }
        public int ProgramId { get; set; }
        public string UserCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string AreaOfficeName { get; set; } = string.Empty;
        public int? DivisionId { get; set; }
        public string? DivisionName { get; set; }
        public int? DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public int? ThanaId { get; set; }
        public string? ThanaName { get; set; }
        public int? EntryBy { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public int ProviderCount { get; set; }
        public List<UserWiseProviderAssignDetailDao> Providers { get; set; } = new();
    }

    public class UserWiseProviderAssignDetailDao
    {
        public int UserWiseProviderAssignDetailId { get; set; }
        public int UserWiseProviderAssignMasterId { get; set; }
        public int ProviderId { get; set; }
        public int? ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public int? DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public int? ThanaId { get; set; }
        public string? ThanaName { get; set; }
        public string? ProviderCode { get; set; }
        public string? ProviderName { get; set; }
        public string? MobileNo { get; set; }
        public string? PresentAddress { get; set; }
        public string? WardOrMarket { get; set; }
        public string? Outlet { get; set; }
    }
}
