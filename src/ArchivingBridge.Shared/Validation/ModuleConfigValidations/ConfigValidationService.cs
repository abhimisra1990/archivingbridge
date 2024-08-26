// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Contracts;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Settings;
using Bosch.Nexeed.ArchivingBridge.Validation.ModuleConfigValidations;
using Microsoft.Extensions.Logging;
using static Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration.ModuleConfig;

namespace Bosch.Nexeed.ArchivingBridge.Validation
{
  /// <summary>
  /// ValidationService for validating the API calls
  /// </summary>
  public class ConfigValidationService : IConfigValidator
  {
    #region Private Properties
    private readonly ILogger<ConfigValidationService> _logger;
    private readonly IValidationService _validationService;
    #endregion

    #region Constants
    protected const string ADAPTER = "adapter";
    protected const string ARCHIVE_ROUTE_PARAMETERS = "archiveRouteParameters";
    protected const string ADAPTER_TYPE = "adapterType";
    #endregion

    #region Constructor
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="validationService"></param>
    public ConfigValidationService(ILogger<ConfigValidationService> logger, IValidationService validationService)
    {
      _logger = logger;
      _validationService = validationService;
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Validate Parameters
    /// </summary>
    /// <param name="parameters"></param>
    /// <returns></returns>
    public List<string?> ValidateParameters(Dictionary<string, object> parameters)
    {
      try
      {
        var validationResults = new List<ValidationResult>();

        foreach (var param in parameters)
        {
          switch (param.Value)
          {
            case Guid guidValue:
              validationResults.AddRange(_validationService.ValidateGuidId(param.Key, guidValue, validationResults));
              break;
            case string stringValue:
              validationResults.AddRange(_validationService.ValidateString(param.Key, stringValue, validationResults));
              break;
            case ModuleConfig moduleConfig:
              validationResults.AddRange(ValidateConfigSettings(moduleConfig));
              validationResults.AddRange(_validationService.Validate(moduleConfig));
              break;
            case JsonDocument document:
              validationResults.AddRange(ValidateSection(param.Key, document));
              break;
            default:
              break;
          }

        }
        ///Return Validation Errors
        if (validationResults.Count > 0)
        {
          _logger.LogInformation($"Validation failed!. Total failures: {validationResults.Count}");
          return validationResults.Select(r => r.ErrorMessage).ToList();
        }
        return new List<string?>();
      }
      catch (Exception ex)
      {
        _logger.LogError($"Error occurred during validation process, error:{ex.Message}");
        throw;
      }
    }
    #endregion

    #region Private Methods

    /// <summary>
    /// Validate settings based on adapter type
    /// </summary>
    /// <param name="moduleConfig"></param>
    /// <returns></returns>
    /// <exception cref="KeyNotFoundException"></exception>
    private List<ValidationResult> ValidateConfigSettings(ModuleConfig moduleConfig)
    {
      List<ValidationResult> validationResult = new List<ValidationResult>();
      //Validate ContentFormat
      ContentFormat contentFormat = moduleConfig.Settings.GetContentFormatSection();
      validationResult.AddRange(ValidateContentFormat(contentFormat));

      //Validate Module Section
      Module moduleSection = moduleConfig.Settings.GetModuleSection();
      validationResult.AddRange(ValidateModuleSection(moduleSection));

      //Validate AdapterType
      string adapterType = moduleConfig.AdapterType.ToLower();
      validationResult.AddRange(ValidateAdapterSection(adapterType, moduleConfig.Settings));

      return validationResult;
    }

    /// <summary>
    /// Handle /validate extra properties present in the request
    /// </summary>
    /// <param name="contentFormat"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    private List<ValidationResult> HandleAdditionalProperties(List<ConfigDataModelValidation> configDatas)
    {
      if (configDatas == null)
        return new List<ValidationResult>();

      return configDatas
          .Where(configData => configData?.AdditionalData != null)
          .SelectMany(configData => configData.AdditionalData
              .Select(property => new ValidationResult($"Invalid property '{property.Key}' found in the request")))
          .ToList();
    }

    /// <summary>
    /// Validate data based on section
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    private List<ValidationResult> ValidateSection(string section, JsonDocument document)
    {
      List<ValidationResult> validationResult = new List<ValidationResult>();
      Dictionary<string, JsonDocument> settings = new Dictionary<string, JsonDocument>() { { section, document } };

      switch (section)
      {
        case Sections.ContentFormat:
          ContentFormat contentFormat = settings.GetContentFormatSection();
          validationResult.AddRange(ValidateContentFormat(contentFormat));
          break;
        case Sections.Module:
          Module moduleSettings = settings.GetModuleSection();
          validationResult.AddRange(ValidateModuleSection(moduleSettings));
          break;
        case Sections.Adapter:
          string? adapterType = GetAdapterType(document);
          validationResult.AddRange(ValidateAdapterSection(adapterType, settings));
          break;
        default:
          validationResult.Add(new ValidationResult("Invalid Section"));
          break;

      }
      return validationResult;
    }

    /// <summary>
    /// Validate the content format settings
    /// </summary>
    /// <param name="validationResults"></param>
    /// <param name="contentFormat"></param>
    /// <returns></returns>
    public List<ValidationResult> ValidateContentFormat(ContentFormat contentFormat)
    {
      List<ValidationResult> validationResults =
      [
        .. _validationService.Validate(contentFormat),
        .. _validationService.Validate(contentFormat.Schema),
        .. HandleAdditionalProperties(new List<ConfigDataModelValidation>() { contentFormat, contentFormat.Schema })
      ];
      return validationResults;
    }
    /// <summary>
    /// Validate module section
    /// </summary>
    /// <param name="validationResults"></param>
    /// <param name="module"></param>
    /// <returns></returns>
    public List<ValidationResult> ValidateModuleSection(Module module)
    {
      List<ValidationResult> validationResults =
      [
        .. _validationService.Validate(module),
        .. HandleAdditionalProperties(new List<ConfigDataModelValidation>() { module })
      ];
      return validationResults;
    }

    /// <summary>
    /// Validate Adapter sections
    /// </summary>
    /// <param name="validationResults"></param>
    /// <param name="adapterType"></param>
    /// <param name="settings"></param>
    /// <returns></returns>
    public List<ValidationResult> ValidateAdapterSection(string? adapterType, Dictionary<string, JsonDocument>? settings)
    {
      bool IsArchParamvalidationRequired = false;
      if (settings != null && settings.TryGetValue(ADAPTER, out var adaperJsonDocument)
&& adaperJsonDocument.RootElement.TryGetProperty(ARCHIVE_ROUTE_PARAMETERS, out JsonElement archiveRouteParameters))
      {
        IsArchParamvalidationRequired = true;
      }
      List<ValidationResult> validationResults = new List<ValidationResult>();
      switch (adapterType)
      {
        case GlobalConst.SupportedArchivingSystems.ProductionArchive:
          ProdAdapter proAdapter = settings.GetProdAdapterSettings();
          validationResults.AddRange(_validationService.Validate(proAdapter));
          validationResults.AddRange(_validationService.Validate(proAdapter.UIInformation));
          validationResults.AddRange(_validationService.Validate(proAdapter.ImportSettings));
          validationResults.AddRange(_validationService.Validate(proAdapter.ExportSettings));
          validationResults.AddRange(_validationService.Validate(proAdapter.DataTypes));
          validationResults.AddRange(_validationService.Validate(proAdapter.CmdSettings));
          validationResults.AddRange(HandleAdditionalProperties(
            new List<ConfigDataModelValidation>() {
              proAdapter, proAdapter.UIInformation, proAdapter.ImportSettings, 
              proAdapter.ExportSettings, proAdapter.DataTypes, proAdapter.CmdSettings }));
          break;
        case GlobalConst.SupportedArchivingSystems.FileSystem:
          FileAdapter fsAdapter = settings.GetFileAdapterSettings();
          validationResults.AddRange(_validationService.Validate(fsAdapter));
          validationResults.AddRange(_validationService.Validate(fsAdapter.UIInformation));
          validationResults.AddRange(HandleAdditionalProperties(new List<ConfigDataModelValidation>() { fsAdapter, fsAdapter.UIInformation }));
          if (IsArchParamvalidationRequired)
          { validationResults.AddRange(_validationService.ValidateArchiveRouteParameters(fsAdapter.ArchiveRouteParameters)); }
          break;
        default:
          validationResults.Add(new ValidationResult("Invalid AdapterType"));
          break;
      }
      return validationResults;
    }

    /// <summary>
    /// GetAdapterType
    /// </summary>
    /// <param name="document"></param>
    /// <returns></returns>
    private string? GetAdapterType(JsonDocument document)
    {
      if (document.RootElement.TryGetProperty("name", out JsonElement nameElement))
      {
        return nameElement.GetString();
      }
      return null;
    }
    #endregion


  }
}
