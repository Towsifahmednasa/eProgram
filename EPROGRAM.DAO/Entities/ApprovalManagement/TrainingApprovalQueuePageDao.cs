using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ApprovalManagement
{
    public class TrainingApprovalQueuePageDao
    {
        public List<TrainingApprovalQueueRowDao> Rows { get; set; } = new List<TrainingApprovalQueueRowDao>();
    }
}
