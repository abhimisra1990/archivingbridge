
namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities
{
  public partial class ConfigSetting
  {
    public Guid TenantId { get; set; }
    public string ModuleId { get; set; } = null!;
    /// <summary>
    /// Supported types: prod-archive, filesystem
    /// </summary>
    public string AdapterType { get; set; } = null!;
    public string? ConfigData { get; set; }
    public DateTimeOffset LastChanged { get; set; }
    public Guid Identifier { get; set; }
  }
}
