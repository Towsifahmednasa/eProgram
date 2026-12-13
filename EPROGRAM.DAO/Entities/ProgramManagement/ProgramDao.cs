using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class ProgramDao
    {
        public int ProjectId { get; set; }

        public string ProjectCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string? ProjectObjective { get; set; }
        public string? ProjectGoal { get; set; }
        public string? ProviderCodePrefix { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool NewProviderGroup { get; set; }
        public bool IsFieldVisitChecklistRequired { get; set; }
        public bool IsProviderTrainingRequired { get; set; }

        public byte? StartingMonthId { get; set; }
        public byte? ReportingCycleMonths { get; set; }

        public int? DonorId { get; set; }
        public string? DonorCoordinator { get; set; }
        public string? DonorName { get; set; }
        public int? UserId { get; set; }
        public string? SMCCoordinatorName { get; set; }

        public int? EntryBy { get; set; }
        public DateTime EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        // Multi-select IDs
        public List<int> ProviderGroupIds { get; set; } = new();
        public List<int> ProviderGroupDescriptionIds { get; set; } = new();
        public List<int> ProjectKeyIndicatorIds { get; set; } = new();
        public List<int> DocumentTypeIds { get; set; } = new();

        // Program period (contract info)
        public ProgramPeriodDao? ProgramPeriod { get; set; }
        public List<ProgramPeriodDao> ProgramPeriods { get; set; } = new();
    }

}
