
namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities
{
  public class ConfigSetting
  {
    public Guid TenantId { get; set; }
    public string ModuleId { get; set; } = null!;

    /// <summary>
    /// Supported types: prod-archive, filesystem
    /// </summary>
    public string AdapterType { get; set; } = null!;
    /// <summary> 
    /// Added ModuleConfig for handling Arch.Route parameters
    /// </summary>
    public string? ModuleConfig { get; set; } = null!;
    public string? ConfigData { get; set; }
    public DateTimeOffset LastChanged { get; set; }
    public Guid Identifier { get; set; }
  }
}
