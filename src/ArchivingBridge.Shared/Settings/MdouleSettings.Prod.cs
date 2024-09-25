// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Bosch.Nexeed.ArchivingBridge.Validation;

namespace Bosch.Nexeed.ArchivingBridge.Settings
{
  /// <summary>
  /// DataTypes class for validate the configuration under adapter class dataTypes parameter
  /// </summary>
  public class DataTypes : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniquepart_id' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniquepart_id")]
    public string UniquePartId { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'serial_number' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("serial_number")]
    public string SerialNumber { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'serial_number_date' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("serial_number_date")]
    public string SerialNumberDate { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'part_attribute' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("part_attribute")]
    public string PartAttribute { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'type_number' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("type_number")]
    public string TypeNumber { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'type_variant' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("type_variant")]
    public string TypeVariant { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'result_date' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("result_date")]
    public string ResultDate { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'result_state' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("result_state")]
    public string ResultState { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'batch' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("batch")]
    public string Batch { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'part_class' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("part_class")]
    public string PartClass { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'product' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("product")]
    public string Product { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'package_id' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("package_id")]
    public string PackageId { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'packaging_result_date' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("packaging_result_date")]
    public string PackagingResultDate { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'progress_date' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("progress_date")]
    public string ProgressDate { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'lastknown_proc_no' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("lastknown_proc_no")]
    public string LastknownProcNo { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'hash_code' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("hash_code")]
    public string HashCode { get; set; } = null!;
  }

  /// <summary>
  /// CmdSettings class for validate the configuration under adapter class cmdSettings parameter
  /// </summary>
  public class CmdSettings : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'docType' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("docType")]
    public string DocType { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveId' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("archiveId")]
    public string ArchiveId { get; set; } = null!;
  }

  /// <summary>
  /// ExportSettings class for validate the configuration under adapter class exportSettings parameter
  /// </summary>
  public class ExportSettings : ConfigDataModelValidation
  {
    [Required(ErrorMessage = "'maxBundleSize' field is required")]
    [JsonPropertyName("maxBundleSize")]
    public int MaxBundleSize { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'ciInputShare' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("ciInputShare")]
    public string CiInputShare { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'tempDataPath' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("tempDataPath")]
    public string TempDataPath { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'targetDbConnectionString' field is required")]
    [MaxLength(500)]
    [JsonPropertyName("targetDbConnectionString")]
    public string TargetDbConnectionString { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueIdentifierPropertyName' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueIdentifierPropertyName")]
    public string UniqueIdentifierPropertyName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueIdentifierColumnName' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueIdentifierColumnName")]
    public string UniqueIdentifierColumnName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueDatePropertyName' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueDatePropertyName")]
    public string UniqueDatePropertyName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueDateColumnName' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("uniqueDateColumnName")]
    public string UniqueDateColumnName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'exportTimeout' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("exportTimeout")]
    public string ExportTimeout { get; set; } = null!;
  }

  /// <summary>
  /// ImportSettings class for validate the configuration under adapter class importSettings parameter
  /// </summary>
  public class ImportSettings : ConfigDataModelValidation
  {
    [Required(ErrorMessage = "'datasource' field is required")]
    [JsonPropertyName("datasource")]
    public DataSource DataSource { get; set; } = null!;
  }
  /// <summary>
  /// IxAttribSettings
  /// </summary>
  public class IxAttribSettings : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'accessTableNamePattern' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("accessTableNamePattern")]
    public string AccessTableNamePattern { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'tableNamePattern' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("tableNamePattern")]
    public string TableNamePattern { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'documentFormat' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("documentFormat")]
    public string DocumentFormat { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archivingDateExpression' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("archivingDateExpression")]
    public string ArchivingDateExpression { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'docIdType' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("docIdType")]
    public string DocIdType { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveIdType' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("archiveIdType")]
    public string ArchiveIdType { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'dateTimeFormat' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [StringComparison("YYYY-MM-DD HH24:MI:SS.FF TZH:TZM", StringComparisonType.Equal)]
    [JsonPropertyName("dateTimeFormat")]
    public string DateTimeFormat { get; set; } = null!;
  }

  /// <summary>
  /// Model for DataSource
  /// </summary>
  public class DataSource : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'url' field is required")]
    [MaxLength(500)]
    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;

    [JsonPropertyName("parameters")]
    public Parameters Parameters { get; set; } = null!;
  }
  /// <summary>
  /// Parameters class for validate the configuration under data source parameter
  /// </summary>
  public class Parameters : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'version' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("version")]
    public string Version { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'contrepl' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("contrepl")]
    public string ContRep { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'docid' field is required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    [JsonPropertyName("docid")]
    public string DocId { get; set; } = null!;
  }
}
