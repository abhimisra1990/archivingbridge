// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;

public class ProdArchiveConfig
{
  [JsonPropertyName("name")]
  public string Name { get; set; } = string.Empty;

  [JsonPropertyName("exportWorkers")]
  public int ExportWorkers { get; set; }

  [JsonPropertyName("removeBundleEntriesFromDb")]
  public bool RemoveBundleEntriesFromDb { get; set; }

  [JsonPropertyName("archiveId")]
  public string ArchiveId { get; set; } = string.Empty;

  [JsonPropertyName("exportSettings")]
  public ExportSettings? Export { get; set; }

  [JsonPropertyName("importSettings")]
  public ImportSettings? Import { get; set; }

  [JsonPropertyName("dataTypes")]
  public Dictionary<string, string>? DataTypes { get; set; }

  [JsonPropertyName("ixAttribSettings")]
  public IxAttribSettings? IxAttrib { get; set; }

  [JsonPropertyName("cmdSettings")]
  public CmdSettings? Commmands { get; set; }
}

public class CmdSettings
{
  [JsonPropertyName("docType")]
  public string DocType { get; set; } = string.Empty;

  [JsonPropertyName("archiveId")]
  public string ArchiveId { get; set; } = string.Empty;
}

public class DatasourceSettings
{
  [JsonPropertyName("url")]
  public string Url { get; set; } = string.Empty;

  [JsonPropertyName("parameters")]
  public Dictionary<string, string>? Parameters { get; set; }
}

public class ExportSettings
{
  [JsonPropertyName("maxBundleSize")]
  public int MaxBundleSize { get; set; }

  [JsonPropertyName("ciInputShare")]
  public string CiInputShare { get; set; } = string.Empty;

  [JsonPropertyName("tempDataPath")]
  public string TempDataPath { get; set; } = string.Empty;

  [JsonPropertyName("targetDbConnectionString")]
  public string TargetDbConnectionString { get; set; } = string.Empty;

  [JsonPropertyName("uniqueIdentifierColumnName")]
  public string UniqueIdentifierColumnName { get; set; } = string.Empty;

  [JsonPropertyName("uniqueIdentifierPropertyName")]
  public string UniqueIdentifierPropertyName { get; set; } = string.Empty;

  [JsonPropertyName("uniqueDateColumnName")]
  public string UniqueDateColumnName { get; set; } = string.Empty;

  [JsonPropertyName("uniqueDatePropertyName")]
  public string UniqueDatePropertyName { get; set; } = string.Empty;

  [JsonPropertyName("exportTimeout")]
  public string ExportTimeout { get; set; } = string.Empty;
}

public class ImportSettings
{
  [JsonPropertyName("verifyFiles")]
  public bool VerifyFiles { get; set; }

  [JsonPropertyName("datasource")]
  public DatasourceSettings? Datasource { get; set; }
}

public class IxAttribSettings
{
  [JsonPropertyName("accessTableNamePattern")]
  public string AccessTableNamePattern { get; set; } = string.Empty;

  [JsonPropertyName("tableNamePattern")]
  public string TableNamePattern { get; set; } = string.Empty;

  [JsonPropertyName("documentFormat")]
  public string DocumentFormat { get; set; } = string.Empty;

  [JsonPropertyName("archivingDateExpression")]
  public string ArchivingDateExpression { get; set; } = string.Empty;

  [JsonPropertyName("docIdType")]
  public string DocIdType { get; set; } = string.Empty;

  [JsonPropertyName("archiveIdType")]
  public string ArchiveIdType { get; set; } = string.Empty;

  [JsonPropertyName("dateTimeFormat")]
  public string DateTimeFormat { get; set; } = string.Empty;
}
