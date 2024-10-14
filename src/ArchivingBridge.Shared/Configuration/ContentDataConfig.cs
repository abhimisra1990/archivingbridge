// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Configuration;

public class ContentDataConfig
{
  [JsonPropertyName("schema")]
  public JsonDocument? Schema { get; set; }

  [JsonPropertyName("validationEnabled")]
  public bool ValidationEnabled { get; set; }
}
