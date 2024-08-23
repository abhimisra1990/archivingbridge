// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Bosch.Nexeed.ArchivingBridge.Validation;

namespace Bosch.Nexeed.ArchivingBridge.Settings
{
  /// <summary>
  /// DataTypes class for validate the configuration under adapter class dataTypes parameter
  /// </summary>
  public class DataTypes
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniquepart_id' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniquepart_id")]
    public string UniquePartId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'serial_number' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("serial_number")]
    public string SerialNumber { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'serial_number_date' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("serial_number_date")]
    public string SerialNumberDate { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'part_attribute' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("part_attribute")]
    public string PartAttribute { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'type_number' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("type_number")]
    public string TypeNumber { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'type_variant' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("type_variant")]
    public string TypeVariant { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'result_date' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("result_date")]
    public string ResultDate { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'result_state' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("result_state")]
    public string ResultState { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'batch' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("batch")]
    public string Batch { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'part_class' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("part_class")]
    public string PartClass { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'product' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("product")]
    public string Product { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'package_id' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("package_id")]
    public string PackageId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'packaging_result_date' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("packaging_result_date")]
    public string PackagingResultDate { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'progress_date' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("progress_date")]
    public string ProgressDate { get; set; }
  }

  /// <summary>
  /// CmdSettings class for validate the configuration under adapter class cmdSettings parameter
  /// </summary>
  public class CmdSettings
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'docType' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("docType")]
    public string DocType { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveId' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("archiveId")]
    public string ArchiveId { get; set; }
  }

  /// <summary>
  /// ExportSettings class for validate the configuration under adapter class exportSettings parameter
  /// </summary>
  public class ExportSettings
  {
    [Required(ErrorMessage = "'maxBundleSize' is required")]
    [JsonPropertyName("maxBundleSize")]
    public int MaxBundleSize { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'ciInputShare' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("ciInputShare")]
    public string CiInputShare { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'tempDataPath' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("tempDataPath")]
    public string TempDataPath { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'targetDbConnectionString' is required")]
    [MaxLength(500)]
    [JsonPropertyName("targetDbConnectionString")]
    public string TargetDbConnectionString { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueIdentifierPropertyName' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueIdentifierPropertyName")]
    public string UniqueIdentifierPropertyName { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueIdentifierColumnName' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueIdentifierColumnName")]
    public string UniqueIdentifierColumnName { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueDatePropertyName' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueDatePropertyName")]
    public string UniqueDatePropertyName { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueDateColumnName' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueDateColumnName")]
    public string UniqueDateColumnName { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'exportTimeout' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("exportTimeout")]
    public string ExportTimeout { get; set; }
  }

  /// <summary>
  /// ImportSettings class for validate the configuration under adapter class importSettings parameter
  /// </summary>
  public class ImportSettings
  {
    [Required(ErrorMessage = "'datasource' is required")]
    [JsonPropertyName("datasource")]
    public DataSource Datasource { get; set; }
  }
  /// <summary>
  /// IxAttribSettings
  /// </summary>
  public class IxAttribSettings
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'accessTableNamePattern' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("accessTableNamePattern")]
    public string AccessTableNamePattern { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'tableNamePattern' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("tableNamePattern")]
    public string TableNamePattern { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'documentFormat' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("documentFormat")]
    public string DocumentFormat { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archivingDateExpression' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("archivingDateExpression")]
    public string ArchivingDateExpression { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'docIdType' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("docIdType")]
    public string DocIdType { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveIdType' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("archiveIdType")]
    public string ArchiveIdType { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'dateTimeFormat' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [StringComparison("YYYY-MM-DD HH24:MI:SS.FF TZH:TZM", StringComparisonType.Equal)]
    [JsonPropertyName("dateTimeFormat")]
    public string DateTimeFormat { get; set; }
  }

  /// <summary>
  /// Model for DataSource
  /// </summary>
  public class DataSource
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'url' is required")]
    [MaxLength(500)]
    [JsonPropertyName("url")]
    public string Url { get; set; }

    [JsonPropertyName("parameters")]
    public Parameters Parameters { get; set; }
  }
  /// <summary>
  /// Parameters class for validate the configuration under data source parameter
  /// </summary>
  public class Parameters
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'version' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("version")]
    public string Version { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'contrepl' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("contrepl")]
    public string ContRep { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'docid' is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("docid")]
    public string DocId { get; set; }
  }
}
