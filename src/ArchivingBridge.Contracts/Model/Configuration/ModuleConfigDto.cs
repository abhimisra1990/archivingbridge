using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration
{
  public class ModuleConfigDto
  {
    [JsonProperty("archiveRouteParameters")]
    [Required]
    public string ArchiveRouteParameters { get; set; } = string.Empty!;

    [JsonProperty("adapterType")]
    [Required]
    public string AdapterType { get; set; } = string.Empty!;

    [JsonProperty("uiInformation")]
    [Required]
    public string UIInformation { get; set; } = string.Empty!;
  }
}
