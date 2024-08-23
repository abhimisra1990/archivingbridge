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
    [Required(ErrorMessage = "'schema' is required")]
    [JsonPropertyName("schema")]
    public Schema Schema { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'validationEnabled' is required")]
    [JsonPropertyName("validationEnabled")]
    public bool ValidationEnabled { get; set; }
  }
  /// <summary>
  /// Schema Model
  /// </summary>
  public class Schema
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'type' is required")]
    [JsonPropertyName("type")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Type { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'properties' is required")]
    [JsonPropertyName("properties")]
    public Dictionary<string, object> Properties { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'required' is required")]
    [JsonPropertyName("required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public List<string> Required { get; set; }
  }

  /// <summary>
  /// Section Module, common for both archive types
  /// </summary>
  public class Module
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'url' is required")]
    [JsonPropertyName("url")]
    [MaxLength(500)]
    public string Url { get; set; }

    [Required(ErrorMessage = "'clientName' is required")]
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
    [Required(AllowEmptyStrings = false, ErrorMessage = "'title' is required")]
    [JsonPropertyName("title")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Title { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "'description' is required")]
    [JsonPropertyName("description")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Description { get; set; }
  }
}
