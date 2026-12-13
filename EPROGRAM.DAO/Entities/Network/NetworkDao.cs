using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Network
{
    public class NetworkDao
    {
        public int NetworkId { get; set; }
        public string NetworkName { get; set; } = string.Empty;
        public string NetworkShortName { get; set; } = string.Empty;

        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        // Mapping: Network -> Programs (tbl_NetworkProgramDetail)
        public List<int> ProgramIds { get; set; } = new();
        public int ProgramCount { get; set; }
    }
}
