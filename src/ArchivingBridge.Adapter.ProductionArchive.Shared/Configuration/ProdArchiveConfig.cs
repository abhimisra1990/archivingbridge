// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;

public class ProdArchiveConfig
{
  [JsonPropertyName("name")]
  public string Name { get; set; }

  [JsonPropertyName("exportWorkers")]
  public int ExportWorkers { get; set; }

  [JsonPropertyName("removeBundleEntriesFromDb")]
  public bool RemoveBundleEntriesFromDb { get; set; }

  [JsonPropertyName("archiveId")]
  public string ArchiveId { get; set; }

  [JsonPropertyName("exportSettings")]
  public ExportSettings Export { get; set; }

  [JsonPropertyName("importSettings")]
  public ImportSettings Import { get; set; }

  [JsonPropertyName("dataTypes")]
  public Dictionary<string, string> DataTypes { get; set; }

  [JsonPropertyName("ixAttribSettings")]
  public IxAttribSettings IxAttrib{ get; set; }

  [JsonPropertyName("cmdSettings")]
  public CmdSettings Commmands { get; set; }
}

public class CmdSettings
{
  [JsonPropertyName("docType")]
  public string DocType { get; set; }

  [JsonPropertyName("archiveId")]
  public string ArchiveId { get; set; }
}

public class DatasourceSettings
{
  [JsonPropertyName("url")]
  public string Url { get; set; }

  [JsonPropertyName("parameters")]
  public Dictionary<string, string> Parameters { get; set; }
}

public class ExportSettings
{
  [JsonPropertyName("maxBundleSize")]
  public int MaxBundleSize { get; set; }

  [JsonPropertyName("ciInputShare")]
  public string CiInputShare { get; set; }

  [JsonPropertyName("tempDataPath")]
  public string TempDataPath { get; set; }

  [JsonPropertyName("targetDbConnectionString")]
  public string TargetDbConnectionString { get; set; }

  [JsonPropertyName("uniqueIdentifierColumnName")]
  public string UniqueIdentifierColumnName { get; set; }

  [JsonPropertyName("uniqueIdentifierPropertyName")]
  public string UniqueIdentifierPropertyName { get; set; }

  [JsonPropertyName("uniqueDateColumnName")]
  public string UniqueDateColumnName { get; set; }

  [JsonPropertyName("uniqueDatePropertyName")]
  public string UniqueDatePropertyName { get; set; }

  [JsonPropertyName("exportTimeout")]
  public string ExportTimeout { get; set; }
}

public class ImportSettings
{
  [JsonPropertyName("verifyFiles")]
  public bool VerifyFiles { get; set; }

  [JsonPropertyName("datasource")]
  public DatasourceSettings Datasource { get; set; }
}

public class IxAttribSettings
{
  [JsonPropertyName("accessTableNamePattern")]
  public string AccessTableNamePattern { get; set; }

  [JsonPropertyName("tableNamePattern")]
  public string TableNamePattern { get; set; }

  [JsonPropertyName("documentFormat")]
  public string DocumentFormat { get; set; }

  [JsonPropertyName("archivingDateExpression")]
  public string ArchivingDateExpression { get; set; }

  [JsonPropertyName("docIdType")]
  public string DocIdType { get; set; }

  [JsonPropertyName("archiveIdType")]
  public string ArchiveIdType { get; set; }
  
  [JsonPropertyName("dateTimeFormat")]
  public string DateTimeFormat { get; set; }
}
