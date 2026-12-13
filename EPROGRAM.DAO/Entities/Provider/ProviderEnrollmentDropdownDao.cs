using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Provider
{
    public class ProviderEnrollmentDropdownDao
    {
        public List<ProviderEnrollmentProgramDropdownDao> Programs { get; set; } = new();
        public List<ProviderEnrollmentDivisionalOfficeDropdownDao> DivisionalOffices { get; set; } = new();
        public List<ProviderEnrollmentRegionalOfficeDropdownDao> RegionalOffices { get; set; } = new();
        public List<ProviderEnrollmentAreaOfficeDropdownDao> AreaOffices { get; set; } = new();
        public List<ProviderEnrollmentGeoDivisionDropdownDao> Divisions { get; set; } = new();
        public List<ProviderEnrollmentDistrictDropdownDao> Districts { get; set; } = new();
        public List<ProviderEnrollmentThanaDropdownDao> Thanas { get; set; } = new();
    }

    public class ProviderEnrollmentProgramDropdownDao
    {
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
    }

    public class ProviderEnrollmentDivisionalOfficeDropdownDao
    {
        public int DivisionalOfficeId { get; set; }
        public string DivisionalOfficeName { get; set; } = string.Empty;
    }

    public class ProviderEnrollmentRegionalOfficeDropdownDao
    {
        public int RegionalOfficeId { get; set; }
        public string RegionalOfficeName { get; set; } = string.Empty;
        public int DivisionalOfficeId { get; set; }
    }

    public class ProviderEnrollmentAreaOfficeDropdownDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public int RegionalOfficeId { get; set; }
        public int DivisionalOfficeId { get; set; }
    }

    public class ProviderEnrollmentGeoDivisionDropdownDao
    {
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;
    }

    public class ProviderEnrollmentDistrictDropdownDao
    {
        public int DistrictId { get; set; }
        public string DistrictName { get; set; } = string.Empty;
        public int DivisionId { get; set; }
        public int AreaOfficeId { get; set; }
    }

    public class ProviderEnrollmentThanaDropdownDao
    {
        public int ThanaId { get; set; }
        public string ThanaName { get; set; } = string.Empty;
        public int DistrictId { get; set; }
        public int DivisionId { get; set; }
        public int AreaOfficeId { get; set; }
    }
}
