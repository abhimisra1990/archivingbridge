// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

public class ModuleConfig
{
  [Required(AllowEmptyStrings = false, ErrorMessage = "'identifier' is required")]
  [JsonPropertyName("identifier")]
  public Guid Identifier { get; set; }

  [Required(AllowEmptyStrings = false, ErrorMessage = "'moduleId' is required")]
  [StringLength(GlobalConst.ValueDefaults.IdLength, ErrorMessage = GlobalConst.ErrorMessages.IdValExceeded)]
  [JsonPropertyName("moduleId")]
  [MaxLength(100)]
  public string ModuleId { get; set; } = string.Empty;

  [Required(AllowEmptyStrings = false, ErrorMessage = "'adapterType' is required")]
  [JsonPropertyName("adapterType")]
  [MaxLength(100)]
  public string AdapterType { get; set; } = string.Empty;


  [Required(AllowEmptyStrings = false, ErrorMessage = "'tenantId' is required")]
  [JsonPropertyName("tenantId")]
  [MaxLength(50)]
  public string TenantId { get; set; } = string.Empty;


  [JsonPropertyName("settings")]
  public Dictionary<string, JsonDocument>? Settings { get; set; }

  [JsonIgnore]
  public JToken? ModuleConfiguration { get; set; }

  public static class Sections
  {
    public const string Adapter = "adapter";
    public const string Module = "module";
    public const string ContentFormat = "contentFormat";
  }
}
