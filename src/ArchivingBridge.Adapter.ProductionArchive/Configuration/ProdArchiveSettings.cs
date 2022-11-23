// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Configuration;

public class ProdArchiveSettings
{
  [JsonPropertyName("exportWorkers")]
  public int ExportWorkerThreads { get; set; }

  [JsonPropertyName("targetDbReference")]
  public string TargetDbRef { get; set; }

  [JsonPropertyName("ixAttribSettings")]
  public IxAttributeSettings IxAttributes { get; set; }

  public string ArchiveId { get; set; }
}

public class IxAttributeSettings
{

}