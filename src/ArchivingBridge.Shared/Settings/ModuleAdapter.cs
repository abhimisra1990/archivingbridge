// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Bosch.Nexeed.ArchivingBridge.Validation.CustomValidations;

namespace Bosch.Nexeed.ArchivingBridge.Settings
{

  #region FileAdapter

  /// <summary>
  /// File Adapter
  /// </summary>
  public class FileAdapter : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'name' field is required")]
    [JsonPropertyName("name")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "'exportWorkers' field is required")]
    [JsonPropertyName("exportWorkers")]
    public int? ExportWorkers { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'validationEnabled' field is required")]
    [JsonPropertyName("pathPattern")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string PathPattern { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveRootPath' field is required")]
    [JsonPropertyName("archiveRootPath")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string ArchiveRootPath { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'tempDataPath' field is required")]
    [JsonPropertyName("tempDataPath")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string TempDataPath { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueIdentifierPropertyName' field is required")]
    [JsonPropertyName("uniqueIdentifierPropertyName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string UniqueIdentifierPropertyName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueDatePropertyName' field is required")]
    [JsonPropertyName("uniqueDatePropertyName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string UniqueDatePropertyName { get; set; } = null!;

    [JsonPropertyName("archiveRouteParameters")]
    [ValidateIfPresent("archiveRouteParameters", ErrorMessage = "'archiveRouteParameters' must not be null if present.")]
    [ValidateDictionaryCount(5, nameof(ArchiveRouteParameters))]
    [ValidateDictionaryLength(400, nameof(ArchiveRouteParameters))]
    public Dictionary<string, string> ArchiveRouteParameters { get; set; } = new Dictionary<string, string>();

    [JsonPropertyName("uiInformation")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "'uiInformation' field is required")]
    public UIInformation UIInformation { get; set; } = null!;
  }

  #endregion


  #region ProdctionAdapter
  /// <summary>
  /// Production Adapter
  /// </summary>
  public class ProdAdapter : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'name' field is required")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "'exportWorkers' field is required")]
    [JsonPropertyName("exportWorkers")]
    public int? ExportWorkers { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveId' field is required")]
    [JsonPropertyName("archiveId")]
    public string ArchiveId { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveRouteParameters' field is required")]
    [JsonPropertyName("archiveRouteParameters")]
    [ValidateDictionaryCount(5,nameof(ArchiveRouteParameters))]
    [ValidateDictionaryLength(400, nameof(ArchiveRouteParameters))]
    public Dictionary<string, string> ArchiveRouteParameters { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uiInformation' field is required")]
    [JsonPropertyName("uiInformation")]
    public UIInformation UIInformation { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'exportSettings' field is required")]
    [JsonPropertyName("exportSettings")]
    public ExportSettings ExportSettings { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'importSettings' field is required")]
    [JsonPropertyName("importSettings")]
    public ImportSettings ImportSettings { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'dataTypes' field is required")]
    [JsonPropertyName("dataTypes")]
    public DataTypes DataTypes { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'ixAttribSettings' field is required")]
    [JsonPropertyName("ixAttribSettings")]
    public IxAttribSettings IxAttribSettings { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'cmdSettings' field is required")]
    [JsonPropertyName("cmdSettings")]
    public CmdSettings CmdSettings { get; set; } = null!;
  }
  #endregion

}
