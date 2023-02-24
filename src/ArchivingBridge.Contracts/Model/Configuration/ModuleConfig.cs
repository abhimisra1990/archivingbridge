// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

public class ModuleConfig
{
  [JsonPropertyName("identifier")]
  public Guid Identifier { get; set; }

  [StringLength(GlobalConst.ValueDefaults.IdLength, ErrorMessage = GlobalConst.ErrorMessages.IdValExceeded)]
  [JsonPropertyName("moduleId")]
  public string ModuleId { get; set; }

  [JsonPropertyName("adapterType")]
  public string AdapterType { get; set; }

  [Required(AllowEmptyStrings = true)]
  [JsonPropertyName("tenantId")]
  public string TenantId { get; set; }

  [JsonPropertyName("settings")]
  public Dictionary<string, JsonDocument>? Settings { get; set; }

  public static class Sections
  {
    public const string Adapter = "adapter";
    public const string Module = "module";
    public const string ContentFormat = "contentFormat";
  }
}
