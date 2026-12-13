using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderMasterUpdateDao
    {
        public int ProviderId { get; set; }
        public string ProviderName { get; set; } = "";
        public DateTime? BasicTrainingDate { get; set; }
        public string MobileNo { get; set; } = "";
        public int? ProgramId { get; set; }
        public string PresentAddress { get; set; } = "";
        public string TradeLicense { get; set; } = "";
        public string NID { get; set; } = "";
        public int? DoctorTypeId { get; set; }
        public string DoctorTypeText { get; set; } = "";
        public bool? IsTFOS { get; set; }
        public bool? IsOGSB { get; set; }
        public bool? IsTrainingRequired { get; set; }
        public int? ProviderGroupDescriptionId { get; set; }

        public string FocalPersonName { get; set; } = "";
        public string FocalPersonMobileNo { get; set; } = "";
        public string InstituteNGOAddress { get; set; } = "";
        public string InstituteFocalPersonName { get; set; } = "";
        public string InstituteFocalPersonMobileNo { get; set; } = "";
        public string Gender { get; set; } = "";
        public DateTime? DateOfBirth { get; set; }
        public string Email { get; set; } = "";
        public string MaritalStatus { get; set; } = "";
        public DateTime? DateOfMarriage { get; set; }

        public int? AcademicQualificationId { get; set; }
        public string AcademicQualificationName { get; set; } = "";
        public int? ProfessionalQualificationId { get; set; }
        public string ProfessionalQualificationName { get; set; } = "";
        public int? ThanaId { get; set; }
        public string ThanaName { get; set; } = "";
        public string UnionName { get; set; } = "";
        public string UCC { get; set; } = "";
        public string Outlet { get; set; } = "";
        public string WardOrMarket { get; set; } = "";
        public string OutletName { get; set; } = "";
        public string Remarks { get; set; } = "";
        public bool? IsActive { get; set; }
        public int? DistrictId { get; set; }
        public int? DivisionId { get; set; }
        public string DocumentTypeValuesJson { get; set; } = "";
        public List<ProviderOutletDetailDao>? OutletDetails { get; set; }
    }
}
