// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Settings;
using static Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration.ModuleConfig;

namespace Bosch.Nexeed.ArchivingBridge.Validation
{
  public static class ValidationHelper
  {
    #region constants
    public const int DEFAULT_STRING_MAX_LENGTH = 100;
    #endregion

    #region extension methods
    /// <summary>
    /// Get the file adapter settings
    /// </summary>
    /// <param name="settings"></param>
    /// <returns></returns>
    public static FileAdapter GetFileAdapterSettings(this Dictionary<string, JsonDocument>? settings)
    {
      return settings?[Sections.Adapter]?.Deserialize<FileAdapter>() ?? new FileAdapter();
    }
    /// <summary>
    /// Get the production adapter settings
    /// </summary>
    /// <param name="settings"></param>
    /// <returns></returns>
    public static ProdAdapter GetProdAdapterSettings(this IDictionary<string, JsonDocument>? settings)
    {
      return settings?[Sections.Adapter]?.Deserialize<ProdAdapter>() ?? new ProdAdapter();
    }
    /// <summary>
    /// Get the module settings
    /// </summary>
    /// <param name="settings"></param>
    /// <returns></returns>
    public static Module GetModuleSection(this IDictionary<string, JsonDocument>? settings)
    {
      return settings?[Sections.Module]?.Deserialize<Module>() ?? new Module();
    }
    /// <summary>
    /// Get ContentFormat settings
    /// </summary>
    /// <param name="settings"></param>
    /// <returns></returns>
    public static ContentFormat GetContentFormatSection(this IDictionary<string, JsonDocument>? settings)
    {
      return settings?[Sections.ContentFormat]?.Deserialize<ContentFormat>() ?? new ContentFormat();
    }
    /// <summary>
    /// Return JsonString
    /// </summary>
    /// <param name="settings"></param>
    /// <returns></returns>
    public static string? GetJsonStringForSection(this IDictionary<string, JsonDocument>? settings, string sectionName)
    {
      try
      {
        return settings?[sectionName]?.RootElement.GetRawText();
      }
      catch(KeyNotFoundException)
      {
        return null;
      }
    }
    #endregion
  }
}
