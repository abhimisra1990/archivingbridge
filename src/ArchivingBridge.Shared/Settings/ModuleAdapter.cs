// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Bosch.Nexeed.ArchivingBridge.Validation;

namespace Bosch.Nexeed.ArchivingBridge.Settings
{

  #region FileAdapter

  /// <summary>
  /// File Adapter
  /// </summary>
  public class FileAdapter
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'name' is required")]
    [JsonPropertyName("name")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Name { get; set; }

    [Required(ErrorMessage = "'exportWorkers' is required")]
    [JsonPropertyName("exportWorkers")]
    public int? ExportWorkers { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'validationEnabled' is required")]
    [JsonPropertyName("pathPattern")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string PathPattern { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveRootPath' is required")]
    [JsonPropertyName("archiveRootPath")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string ArchiveRootPath { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'tempDataPath' is required")]
    [JsonPropertyName("tempDataPath")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string TempDataPath { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueIdentifierPropertyName' is required")]
    [JsonPropertyName("uniqueIdentifierPropertyName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string UniqueIdentifierPropertyName { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uniqueDatePropertyName' is required")]
    [JsonPropertyName("uniqueDatePropertyName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string UniqueDatePropertyName { get; set; }

    [JsonPropertyName("archiveRouteParameters")]
    [ValidateDictionaryCount(5, nameof(ArchiveRouteParameters))]
    [ValidateDictionaryLength(400, nameof(ArchiveRouteParameters))]
    public Dictionary<string, string> ArchiveRouteParameters { get; set; }

    [JsonPropertyName("uiInformation")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "'uiInformation' is required")]
    public UIInformation UIInformation { get; set; }
  }

  #endregion


  #region ProdctionAdapter
  /// <summary>
  /// Production Adapter
  /// </summary>
  public class ProdAdapter
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'name' is required")]
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [Required(ErrorMessage = "'exportWorkers' is required")]
    [JsonPropertyName("exportWorkers")]
    public int? ExportWorkers { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveId' is required")]
    [JsonPropertyName("archiveId")]
    public string ArchiveId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'archiveRouteParameters' is required")]
    [JsonPropertyName("archiveRouteParameters")]
    [ValidateDictionaryCount(5,nameof(ArchiveRouteParameters))]
    [ValidateDictionaryLength(400, nameof(ArchiveRouteParameters))]
    public Dictionary<string, string> ArchiveRouteParameters { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'uiInformation' is required")]
    [JsonPropertyName("uiInformation")]
    public UIInformation UIInformation { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'exportSettings' is required")]
    [JsonPropertyName("exportSettings")]
    public ExportSettings ExportSettings { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'importSettings' is required")]
    [JsonPropertyName("importSettings")]
    public ImportSettings ImportSettings { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'dataTypes' is required")]
    [JsonPropertyName("dataTypes")]
    public DataTypes DataTypes { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'ixAttribSettings' is required")]
    [JsonPropertyName("ixAttribSettings")]
    public IxAttribSettings IxAttribSettings { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'cmdSettings' is required")]
    [JsonPropertyName("cmdSettings")]
    public CmdSettings CmdSettings { get; set; }
  }
  #endregion

}
