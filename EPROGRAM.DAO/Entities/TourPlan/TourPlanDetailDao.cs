using System;

namespace EPROGRAM.DAO.Entities.TourPlan
{
    public class TourPlanDetailDao
    {
        public DateTime? PlanDate { get; set; }
        public int? ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
    }
}
