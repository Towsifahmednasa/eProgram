using System;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class ProgramPeriodDao
    {
        public int ProgramPeriodId { get; set; }
        public int? ProgramId { get; set; }
        public DateTime? ContactPeriodFrom { get; set; }
        public DateTime? ContactPeriodTo { get; set; }
        public decimal? ProjectFundingAmount { get; set; }
        public string? PeriodStatus { get; set; }
    }
}
