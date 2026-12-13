using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderMasterListDao
    {
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = "";
        public string ProviderName { get; set; } = "";
        public string MobileNo { get; set; } = "";

        public int? ProgramId { get; set; }
        public string ProgramName { get; set; } = "";
        public string AssignIn { get; set; } = "";
        public string AssignInUser { get; set; } = "";

        public DateTime? BasicTrainingDate { get; set; }
        public int? ProviderGroupDescriptionId { get; set; }
        public string GroupType { get; set; } = "";


        public string PresentAddress { get; set; } = "";
        public string TradeLicense { get; set; } = "";
        public string NID { get; set; } = "";

        public int? DoctorTypeId { get; set; }
        public string DoctorTypeName { get; set; } = "";

        public bool? IsTFOS { get; set; }
        public bool? IsTrainingRequired { get; set; }
        public bool? IsOGSB { get; set; }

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

        public int? DivisionId { get; set; }
        public int? DistrictId { get; set; }
        public int? ThanaId { get; set; }
        public int? UnionId { get; set; }

        public string DivisionName { get; set; } = "";
        public string DistrictName { get; set; } = "";
        public string ThanaName { get; set; } = "";
        public string UnionName { get; set; } = "";
        public string UCC { get; set; } = "";

        public string DivisionalOfficeName { get; set; } = "";
        public string RegionalOfficeName { get; set; } = "";
        public string AreaOfficeName { get; set; } = "";
        public int? DivisionalOfficeId { get; set; }
        public int? RegionalOfficeId { get; set; }
        public int? AreaOfficeId { get; set; }

        public int? UserId { get; set; }
        public string UserName { get; set; } = "";

        public string Outlet { get; set; } = "";
        public string WardOrMarket { get; set; } = "";
        public string Latitude { get; set; } = "";
        public string Longitude { get; set; } = "";
        public string Remark { get; set; } = "";

        public DateTime? ApprovalDate { get; set; }
        public int? DropoutRequestId { get; set; }
        public byte? ApprovalStatus { get; set; }
        public string ApprovalStatusText { get; set; } = "";
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ActionAt { get; set; }
        public int? DropoutReasonId { get; set; }
        public string DropoutReasonName { get; set; } = "";
        public string DropoutRequestBy { get; set; } = "";
        public DateTime? CreatedAt { get; set; }
        public string Step1ApproverName { get; set; } = "";
        public DateTime? Step1ActionAt { get; set; }
        public string Step2ApproverName { get; set; } = "";
        public bool IsDropout { get; set; }
        public bool IsActive { get; set; }
        public List<ProviderOutletDetailDao> OutletDetails { get; set; } = new List<ProviderOutletDetailDao>();
    }
}
