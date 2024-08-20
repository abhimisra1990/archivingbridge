// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Bosch.Nexeed.ArchivingBridge.Validation;

namespace Bosch.Nexeed.ArchivingBridge.Settings
{
  /// <summary>
  /// Model for holding content format data
  /// </summary>
  public class ContentFormat
  {
    [Required]
    [JsonPropertyName("schema")]
    public Schema Schema { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("validationEnabled")]
    public bool ValidationEnabled { get; set; }
  }
  /// <summary>
  /// Schema Model
  /// </summary>
  public class Schema
  {
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("type")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Type { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("properties")]
    public Dictionary<string, object> Properties { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public List<string> Required { get; set; }
  }

  /// <summary>
  /// Section Module, common for both archive types
  /// </summary>
  public class Module
  {
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("url")]
    [MaxLength(500)]
    public string Url { get; set; }

    [Required]
    [JsonPropertyName("clientName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string ClientName { get; set; }

  
    [JsonPropertyName("validateHash")]
    public bool ValidateHash { get; set; }

    [JsonPropertyName("maxWorkers")]
    public int MaxWorkers { get; set; }
 
    [JsonPropertyName("downloadRetryCount")]
    public int DownloadRetryCount { get; set; }
    
    [JsonPropertyName("downloadRetryDelayMs")]
    public int DownloadRetryDelayMs { get; set; }
  }

  /// <summary>
  /// Model for holding UI informations
  /// </summary>
  public class UIInformation
  {
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("title")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Title { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("description")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Description { get; set; }
  }
}
