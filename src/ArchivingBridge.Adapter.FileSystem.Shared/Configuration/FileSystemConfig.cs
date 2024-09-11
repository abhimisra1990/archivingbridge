using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration
{
  public class FileSystemConfig
  {
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("exportWorkers")]
    public int ExportWorkers { get; set; }

    [JsonPropertyName("plant")]
    public string Plant { get; set; } = string.Empty;

    [JsonPropertyName("product")]
    public string Product { get; set; } = string.Empty;

    [JsonPropertyName("archiveRootPath")]
    public string ArchiveRootPath { get; set; } = string.Empty;

    [JsonPropertyName("tempDataPath")]
    public string TempDataPath { get; set; } = string.Empty;

    [JsonPropertyName("pathPattern")]
    public string PathPattern { get; set; } = string.Empty;

    [JsonPropertyName("uniqueIdentifierPropertyName")]
    public string UniqueIdentifierPropertyName { get; set; } = string.Empty;

    [JsonPropertyName("uniqueDatePropertyName")]
    public string UniqueDatePropertyName { get; set; } = string.Empty;
  }
}
