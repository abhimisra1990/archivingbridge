// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bosch.Nexeed.ArchivingBridge.Validation;

namespace Bosch.Nexeed.ArchivingBridge.Settings
{
  /// <summary>
  /// Common base class for all config model classes. 
  /// </summary>
  public class ConfigDataModelValidation
  {
    /// <summary>
    /// Added for validating/handling additional data
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = null!;
  }
  /// <summary>
  /// Model for holding content format data
  /// </summary>
  public class ContentFormat : ConfigDataModelValidation
  {
    [Required(ErrorMessage = "'schema' field is required")]
    [JsonPropertyName("schema")]
    public Schema Schema { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'validationEnabled' field is required")]
    [JsonPropertyName("validationEnabled")]
    public bool ValidationEnabled { get; set; }
  }
  /// <summary>
  /// Schema Model
  /// </summary>
  public class Schema : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'type' field is required")]
    [JsonPropertyName("type")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Type { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'properties' field is required")]
    [JsonPropertyName("properties")]
    public Dictionary<string, object> Properties { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'required' field is required")]
    [JsonPropertyName("required")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public List<string> Required { get; set; } = null!;
  }

  /// <summary>
  /// Section Module, common for both archive types
  /// </summary>
  public class Module : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'url' field is required")]
    [JsonPropertyName("url")]
    [MaxLength(500)]
    public string Url { get; set; } = null!;

    [Required(ErrorMessage = "'clientName' field is required")]
    [JsonPropertyName("clientName")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string ClientName { get; set; } = null!;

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
  public class UIInformation : ConfigDataModelValidation
  {
    [Required(AllowEmptyStrings = false, ErrorMessage = "'title' field is required")]
    [JsonPropertyName("title")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Title { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "'description' field is required")]
    [JsonPropertyName("description")]
    [MaxLength(ValidationHelper.DEFAULT_STRING_MAX_LENGTH)]
    public string Description { get; set; } = null!;

  }
}
