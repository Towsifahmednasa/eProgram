using System;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class DonorDao
    {
        public int DonorId { get; set; }
        public string DonorCode { get; set; } = string.Empty;
        public string DonorName { get; set; } = string.Empty;
        /// <summary>
        /// 'L' = Local, 'I' = International
        /// </summary>
        public string DonorType { get; set; } = "L";

        public string DonorContactPerson { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
