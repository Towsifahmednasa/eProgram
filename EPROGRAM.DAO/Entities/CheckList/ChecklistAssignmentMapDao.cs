using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.CheckList
{
    public class ChecklistAssignmentMapDao
    {
        public int SetId { get; set; }
        public int ProgramId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class ChecklistAssignmentRowDao
    {
        public int AssignmentId { get; set; }
        public int SetId { get; set; }
        public string SetCode { get; set; } = "";
        public string SetName { get; set; } = "";
        public int VersionNo { get; set; }
        public bool SetIsActive { get; set; }
        public bool IsActive { get; set; } = true;
        public string ProgramNames { get; set; } = "";
        public string ProgramIdsCsv { get; set; } = "";
    }

    public class ChecklistAssignmentEditDao
    {
        public int SetId { get; set; }
        public List<int> ProgramIds { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }

    public class ChecklistAssignmentProgramDao
    {
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = "";
        public string ProgramShortName { get; set; } = "";
        public string ProgramCode { get; set; } = "";
        public bool IsActive { get; set; }
    }
}
