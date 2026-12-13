using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.ProgramManagement
{
    public class ProgramDocumentTypeDao
    {
        /// <summary>
        /// PK of the Program-Document-Type mapping row.
        /// </summary>
        public int ProgramDocTypeId { get; set; }

        /// <summary>
        /// FK → Program master (e.g. tbl_PM_Program.ProgramId).
        /// </summary>
        public int ProgramId { get; set; }

        /// <summary>
        /// FK → Document Type master (e.g. tbl_Program_DocumentType.DocumentTypeId).
        /// </summary>
        public int DocumentTypeId { get; set; }

        /// <summary>
        /// Active / Inactive status.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Audit: created by.
        /// </summary>
        public int? EntryBy { get; set; }

        /// <summary>
        /// Audit: created on.
        /// </summary>
        public DateTime EntryDate { get; set; }

        /// <summary>
        /// Audit: last updated by.
        /// </summary>
        public int? UpdateBy { get; set; }

        /// <summary>
        /// Audit: last updated on.
        /// </summary>
        public DateTime? UpdateDate { get; set; }
    }
}
