using System;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderUploadRowDao
    {
        public int? ProviderId { get; set; }
        public string ProgramCode { get; set; } = "";
        public string ProviderCode { get; set; } = "";
        public string ProviderName { get; set; } = "";
        public string MobileNo { get; set; } = "";
        public string NID { get; set; } = "";
        public string Email { get; set; } = "";
        public string DescriptionCode { get; set; } = "";
        public DateTime? BasicTrainingDate { get; set; }
        public string DoctorType { get; set; } = "";
        public bool? IsTFOS { get; set; }
        public bool? IsOGSB { get; set; }
        public bool? IsActive { get; set; }
        public string Gender { get; set; } = "";
        public DateTime? DateOfBirth { get; set; }
        public string MaritalStatus { get; set; } = "";
        public DateTime? DateOfMarriage { get; set; }
        public string PresentAddress { get; set; } = "";
        public string ThanaCode { get; set; } = "";
        public string UnionName { get; set; } = "";
        public string Outlet { get; set; } = "";
        public string WardOrMarket { get; set; } = "";
        public string Remarks { get; set; } = "";
        public string TradeLicense { get; set; } = "";
        public string FocalPersonName { get; set; } = "";
        public string FocalPersonMobileNo { get; set; } = "";
        public string LoginName { get; set; } = "";
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
