using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.ApprovalManagement
{
    public class ProviderDropoutApprovalQueuePageDao
    {
        public List<ProviderDropoutApprovalQueueRowDao> Rows { get; set; } = new List<ProviderDropoutApprovalQueueRowDao>();
    }
}
