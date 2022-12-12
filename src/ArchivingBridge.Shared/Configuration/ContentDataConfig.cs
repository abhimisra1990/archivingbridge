// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Configuration;

public class ContentDataConfig
{
  [JsonPropertyName("schema")]
  public string Schema { get; set; }

  [JsonPropertyName("dataTypes")]
  public Dictionary<string, string> DataTypes { get; set; }
}