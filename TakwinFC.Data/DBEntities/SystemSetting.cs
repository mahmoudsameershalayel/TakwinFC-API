using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class SystemSetting : BaseEntity
{
    public string SettingKey { get; set; } = string.Empty;
    public string? SettingValue { get; set; }
    public string? Category { get; set; }
}
