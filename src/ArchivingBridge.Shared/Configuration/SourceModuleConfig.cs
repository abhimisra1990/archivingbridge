// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Configuration;

public class SourceModuleConfig
{
  [JsonPropertyName("url")]
  public string Url { get; set; }

  [JsonPropertyName("clientName")]
  public string ClientName { get; set; }

  [JsonPropertyName("validateHash")]
  public bool ValidateHash { get; set; }

  /// <summary>
  /// Creates a new instance of type <see cref="SourceModuleConfig"/>.
  /// </summary>
  public SourceModuleConfig()
  {
    ValidateHash = true;
  }
}