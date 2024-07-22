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
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("name")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Name { get; set; }

    [Required]
    [JsonPropertyName("exportWorkers")]
    public int ExportWorkers { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("pathPattern")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string PathPattern { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("archiveRootPath")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string ArchiveRootPath { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("tempDataPath")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string TempDataPath { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("uniqueIdentifierPropertyName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string UniqueIdentifierPropertyName { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("uniqueDatePropertyName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string UniqueDatePropertyName { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("archiveRouteParameters")]
    [ValidateDictionaryCount(5, nameof(ArchiveRouteParameters))]
    [ValidateDictionaryLength(400, nameof(ArchiveRouteParameters))]
    public Dictionary<string, string> ArchiveRouteParameters { get; set; }

    [JsonPropertyName("uiInformation")]
    [Required(AllowEmptyStrings = false)]
    public UIInformation UIInformation { get; set; }
  }

  #endregion


  #region ProdctionAdapter
  /// <summary>
  /// Production Adapter
  /// </summary>
  public class ProdAdapter
  {
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("exportWorkers")]
    public int ExportWorkers { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("archiveId")]
    public string ArchiveId { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("archiveRouteParameters")]
    [ValidateDictionaryCount(5,nameof(ArchiveRouteParameters))]
    [ValidateDictionaryLength(400, nameof(ArchiveRouteParameters))]
    public Dictionary<string, string> ArchiveRouteParameters { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("uiInformation")]
    public UIInformation UIInformation { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("exportSettings")]
    public ExportSettings ExportSettings { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("importSettings")]
    public ImportSettings ImportSettings { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("dataTypes")]
    public DataTypes DataTypes { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("ixAttribSettings")]
    public IxAttribSettings IxAttribSettings { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("cmdSettings")]
    public CmdSettings CmdSettings { get; set; }
  }
  #endregion

}
