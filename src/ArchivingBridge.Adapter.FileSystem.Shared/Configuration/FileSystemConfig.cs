using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration
{
  public class FileSystemConfig
  {
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("exportWorkers")]
    public int ExportWorkers { get; set; }

    [JsonPropertyName("plant")]
    public string Plant { get; set; }

    [JsonPropertyName("product")]
    public string Product { get; set; }

    [JsonPropertyName("archiveRootPath")]
    public string ArchiveRootPath { get; set; }

    [JsonPropertyName("tempDataPath")]
    public string TempDataPath { get; set; }

    [JsonPropertyName("pathPattern")]
    public string PathPattern { get; set; }

    [JsonPropertyName("uniqueIdentifierPropertyName")]
    public string UniqueIdentifierPropertyName { get; set; }

    [JsonPropertyName("uniqueDatePropertyName")]
    public string UniqueDatePropertyName { get; set; }
  }
}
