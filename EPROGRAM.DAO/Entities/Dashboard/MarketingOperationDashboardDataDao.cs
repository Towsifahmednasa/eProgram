using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MarketingOperationDashboardDataDao
    {
        public List<MarketingProductFilterDao> Products { get; set; } = new List<MarketingProductFilterDao>();
        public List<MarketingSalesTargetAchievementDao> SalesTargetAchievement { get; set; } = new List<MarketingSalesTargetAchievementDao>();
        public List<MarketingRevenueTargetAchievementDao> RevenueTargetAchievement { get; set; } = new List<MarketingRevenueTargetAchievementDao>();
        public MarketingRevenueSummaryDao RevenueSummary { get; set; } = new MarketingRevenueSummaryDao();
        public List<MarketingRevenueGrowthDao> RevenueGrowth { get; set; } = new List<MarketingRevenueGrowthDao>();
        public List<MarketingMarginGrowthDao> MarginGrowth { get; set; } = new List<MarketingMarginGrowthDao>();
        public List<MarketingSalesVolumeGrowthDao> SalesVolumeGrowth { get; set; } = new List<MarketingSalesVolumeGrowthDao>();
    }

    public class MarketingProductFilterDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
    }

    public class MarketingSalesTargetAchievementDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string BaseUnit { get; set; } = string.Empty;
        public string SalesUnit { get; set; } = string.Empty;
        public decimal TargetQty { get; set; }
        public decimal ActualQty { get; set; }
        public decimal BaseTargetQty { get; set; }
        public decimal BaseActualQty { get; set; }
        public decimal SalesTargetQty { get; set; }
        public decimal SalesActualQty { get; set; }
    }

    public class MarketingRevenueTargetAchievementDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal TargetRevenue { get; set; }
        public decimal ActualRevenue { get; set; }
    }

    public class MarketingRevenueSummaryDao
    {
        public decimal TargetRevenue { get; set; }
        public decimal ActualRevenue { get; set; }
        public decimal ProviderActualRevenue { get; set; }
        public decimal NonProviderActualRevenue { get; set; }
        public decimal RemainingRevenue { get; set; }
        public decimal AchievementPercent { get; set; }
    }

    public class MarketingRevenueGrowthDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal CurrentRevenue { get; set; }
        public decimal PreviousRevenue { get; set; }
        public decimal RevenueGrowthPercent { get; set; }
    }

    public class MarketingMarginGrowthDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal CurrentRevenue { get; set; }
        public decimal CurrentQty { get; set; }
        public decimal PreviousRevenue { get; set; }
        public decimal PreviousQty { get; set; }
        public decimal CurrentMargin { get; set; }
        public decimal PreviousMargin { get; set; }
        public decimal MarginGrowthPercent { get; set; }
    }

    public class MarketingSalesVolumeGrowthDao
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal CurrentQty { get; set; }
        public decimal PreviousQty { get; set; }
        public decimal SalesGrowthPercent { get; set; }
    }
}
