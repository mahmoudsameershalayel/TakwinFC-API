using Takwin.Data.DBEntities.Common;
using TakwinFC.Data.Enums;

namespace Takwin.Data.DBEntities;

public class SubscriptionPlan : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public SubscriptionPlanType Type { get; set; }
    public decimal Price { get; set; }
    public decimal PriceYearly { get; set; }
    public int MaxPlayers { get; set; }
    public int MaxTeams { get; set; }
    public int MaxCoaches { get; set; }
    public int StorageGB { get; set; }
    public bool IsActive { get; set; } = true;
    public string Currency { get; set; } = "USD";
    public ReportsType ReportsType { get; set; }
    public SupportType SupportType { get; set; }
    public bool AdvancedAnalytics { get; set; }
    public bool AIFeatures { get; set; }
    public bool CustomBranding { get; set; }
    public bool APIAccess { get; set; }
    public string Description { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;
    public bool IsPopular { get; set; }

}
