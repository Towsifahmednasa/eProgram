using System;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderEnrollmentListDao
    {
        public int ProviderId { get; set; }
        public string ProviderName { get; set; } = "";
        public string UserName { get; set; } = "";
        public string ProgramName { get; set; } = "";
        public string DivisionalOfficeName { get; set; } = "";
        public string RegionalOfficeName { get; set; } = "";
        public string AreaOfficeName { get; set; } = "";
        public string MobileNo { get; set; } = "";
        public string NID { get; set; } = "";
        public string Email { get; set; } = "";
        public string ProviderGroupDescriptionName { get; set; } = "";
        public bool? IsTFOS { get; set; }
        public DateTime? BasicTrainingDate { get; set; }
        public bool? IsTrainingRequired { get; set; }
        public string Gender { get; set; } = "";
        public DateTime? DateOfBirth { get; set; }
        public string MaritalStatus { get; set; } = "";
        public string AcademicQualificationName { get; set; } = "";
        public string ProfessionalQualificationName { get; set; } = "";
        public string PresentAddress { get; set; } = "";
        public string DivisionName { get; set; } = "";
        public string DistrictName { get; set; } = "";
        public string ThanaName { get; set; } = "";
        public string UnionName { get; set; } = "";
        public string UCC { get; set; } = "";
        public string WardOrMarket { get; set; } = "";
        public string Remarks { get; set; } = "";
        public string TradeLicense { get; set; } = "";
        public string DoctorTypeName { get; set; } = "";
        public bool? IsOGSB { get; set; }
        public string FocalPersonName { get; set; } = "";
        public string FocalPersonMobileNo { get; set; } = "";
        public string InstituteNGOAddress { get; set; } = "";
        public string InstituteFocalPersonName { get; set; } = "";
        public string InstituteFocalPersonMobileNo { get; set; } = "";
        public string ApprovalStatus { get; set; } = "";
        public DateTime? EntryDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
