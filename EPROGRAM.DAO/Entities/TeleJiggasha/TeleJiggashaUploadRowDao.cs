using System;

namespace EPROGRAM.DAO.Entities.TeleJiggasha
{
    public class TeleJiggashaUploadRowDao
    {
        public DateTime? Date { get; set; }
        public string CallStatus { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string CounselorName { get; set; } = string.Empty;
        public string CounselorGender { get; set; } = string.Empty;
        public string CounselingArea { get; set; } = string.Empty;
        public string CallerName { get; set; } = string.Empty;
        public string CallerAgeGroup { get; set; } = string.Empty;
        public string CallerAge { get; set; } = string.Empty;
        public string CallerSex { get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Upazila { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string ThanaName { get; set; } = string.Empty;
        public string AcademicQualification { get; set; } = string.Empty;
        public string SourceOfShortCode { get; set; } = string.Empty;
        public string NumberOfChild { get; set; } = string.Empty;
        public string Occupation { get; set; } = string.Empty;
        public string MainQuestionAsked { get; set; } = string.Empty;
    }
}
