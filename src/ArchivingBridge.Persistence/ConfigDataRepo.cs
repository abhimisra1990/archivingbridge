// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using System.Text.Json.Nodes;
using AutoMapper;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.DataExport.Helpers;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Bosch.Nexeed.ArchivingBridge.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;


namespace Bosch.Nexeed.ArchivingBridge.Persistence;

public class ConfigDataRepo : DataRepoBase<IConfigSettingsDbContext>, IConfigDataRepo
{
  #region Constants
  protected const string ADAPTER = "adapter";
  protected const string ARCHIVE_ROUTE_PARAMETERS = "archiveRouteParameters";
  protected const string ADAPTER_TYPE = "adapterType";
  protected const string UI_INFORMATION = "uiInformation";
  #endregion
  /// <inheritdoc />
  public ConfigDataRepo(ILogger<ConfigDataRepo> logger, IConfigSettingsDbContext dbContext, IMapper mapper) : base(logger, dbContext, mapper) { }

  #region IConfigDataRepo Members

  /// <inheritdoc />
  public async Task<ModuleConfig?> Read(Guid identifier)
  {
    var item = await _dbContext.ConfigSettings.FindAsync(identifier);
    if (item == null) return null;

    return MapRecord(item);
  }

  /// <inheritdoc />
  public async Task<ModuleConfig?> Read(string moduleId, string tenantId)
  {
    var item = from m in _dbContext.ConfigSettings
               where m.ModuleId.Equals(moduleId) && m.TenantId.Equals(Guid.Parse(tenantId))
               select m;
    //_dbContext.ConfigSettings.FirstOrDefault(i => i.ModuleId.Equals(moduleId) && i.TenantId.Equals(tenantId));

    if (!item.Any()) return null;

    var record = item.First();

    return MapRecord(record);
  }

  /// <inheritdoc />
  public async Task<List<ModuleConfig?>> ReadAll()
  {
    if (!await _dbContext.ConfigSettings.AnyAsync()) return new List<ModuleConfig?>();

    var res = new List<ModuleConfig?>();
    //foreach (var cs in _dbContext.ConfigSettings.AsQueryable())
    foreach (var cs in (from m in _dbContext.ConfigSettings select m).OrderByDescending(x => x.LastChanged))
    {
      res.Add(new ModuleConfig()
      {
        Identifier = cs.Identifier,
        AdapterType = cs.AdapterType,
        ModuleId = cs.ModuleId,
        TenantId = cs.TenantId.ToString(),
        Settings = string.IsNullOrWhiteSpace(cs.ConfigData) ? null : JsonSerializer.Deserialize<Dictionary<string, JsonDocument>>(cs.ConfigData),
        ModuleConfiguration = GetJToken(cs.ModuleConfig)
      });
    }

    return res;
  }

  /// <summary>
  /// Read the configuration from database based on moduleId and tenantId.
  /// </summary>
  /// <param name="moduleId"></param>
  /// <param name="tenantId"></param>
  /// <returns></returns>
  public async Task<List<ModuleConfig>> GetConfigurationData(string moduleId, string tenantId)
  {
    List<ConfigSetting> configSettings = await _dbContext.ConfigSettings
        .Where(cs => cs.ModuleId == moduleId && cs.TenantId.Equals(Guid.Parse(tenantId)))
        .ToListAsync();

    if (configSettings.Count == 0)
    {
      return new List<ModuleConfig>();
    }

    var res = configSettings
        .Select(cs => new ModuleConfig
        {
          Identifier = cs.Identifier,
          AdapterType = cs.AdapterType,
          ModuleId = cs.ModuleId,
          TenantId = cs.TenantId.ToString(),
          Settings = string.IsNullOrWhiteSpace(cs.ConfigData) ? null : JsonSerializer.Deserialize<Dictionary<string, JsonDocument>>(cs.ConfigData)
        })
        .ToList();

    return res;
  }
  /// <summary>
  /// create the configuration to database based on Identifier and tenantId
  /// </summary>
  /// <param name="config"></param>
  /// <param name="tenantId"></param>
  /// <returns></returns>
  public async Task<Guid> Create(ModuleConfig config, string tenantId)
  {
    string? moduleConfig = null;

    if (config.Settings is not null
 && config.Settings.TryGetValue(ADAPTER, out var adapterJsonDocument)
 && adapterJsonDocument.RootElement.TryGetProperty(ARCHIVE_ROUTE_PARAMETERS, out var archiveRouteParameters))
    {
      moduleConfig = JsonSerializer.Serialize(archiveRouteParameters);
    }

    var item = Get(config.ModuleId, tenantId, moduleConfig);
    if (item != null)
    {
      // Note: return 0 guid to indicate, that record already exists!
      // (TODO: Replace with appropriate exception)
      return Guid.Empty;
    }

    if (config.Identifier == Guid.Empty)
      config.Identifier = Guid.NewGuid();

    item = new ConfigSetting
    {
      Identifier = config.Identifier,
      TenantId = Guid.Parse(tenantId),
      ModuleId = config.ModuleId,
      AdapterType = config.AdapterType,
      ConfigData = JsonSerializer.Serialize(config.Settings)
    };

    item.ModuleConfig = moduleConfig;
    var res = await _dbContext.ConfigSettings.AddAsync(item);

    await _dbContext.SaveChangesAsync(CancellationToken.None);

    return res.Entity.Identifier;

  }

  /// <summary>
  ///  Update the configuration based on the Identifier
  /// </summary>
  /// <param name="config"></param>
  /// <param name="identifier"></param>
  /// <returns></returns>
  public async Task<bool> Update(ModuleConfig config, Guid identifier)
  {
    var item = await _dbContext.ConfigSettings.FindAsync(config.Identifier);
    if (item == null) return false;
    Update(item, config);
    return true;
  }
  /// <summary>
  /// Update the configuration in database.
  /// </summary>
  /// <param name="item"></param>
  /// <param name="newItem"></param>
  public void Update(ConfigSetting item, ModuleConfig newItem)
  {
    item.AdapterType = newItem.AdapterType;
    item.ConfigData = JsonSerializer.Serialize(newItem.Settings);
    if (newItem.Settings != null && newItem.Settings.TryGetValue(ADAPTER, out var adaperJsonDocument)
      && adaperJsonDocument.RootElement.TryGetProperty(ARCHIVE_ROUTE_PARAMETERS, out JsonElement archiveRouteParameters))
    {
      item.ModuleConfig = JsonSerializer.Serialize(archiveRouteParameters);
    }
    else
    {
      item.ModuleConfig = null;
    }
    _dbContext.ConfigSettings.Update(item);
    _dbContext.SaveChangesAsync(CancellationToken.None);
  }

  /// <inheritdoc />
  public async Task<bool> Delete(Guid identifier)
  {
    var res = await _dbContext.ConfigSettings.FindAsync(identifier);
    if (res == null) return false;

    await Delete(res);

    return true;
  }

  /// <inheritdoc />
  public async Task<bool> UpdateSetting(Guid identifier, string section, JsonDocument content)
  {
    var item = await _dbContext.ConfigSettings.FindAsync(identifier);
    if (item == null) return false;

    Dictionary<string, JsonDocument> modSettings;
    if (!string.IsNullOrWhiteSpace(item.ConfigData))
      modSettings = JsonSerializer.Deserialize<Dictionary<string, JsonDocument>>(item.ConfigData);
    else
    {
      modSettings = new Dictionary<string, JsonDocument>();
    }

    modSettings[section] = content;

    item.ConfigData = JsonSerializer.Serialize(modSettings);
    _dbContext.ConfigSettings.Update(item);

    await _dbContext.SaveChangesAsync(CancellationToken.None);

    return true;
  }

  /// <inheritdoc />
  public Task<bool> DeleteSetting(string moduleId, string key, string tenantId)
  {
    throw new NotImplementedException();
  }

  public async Task<JsonDocument?> ReadSection(Guid identifier, string section)
  {
    var item = await _dbContext.ConfigSettings.FindAsync(identifier);
    if (item == null) return null;

    var res = JsonSerializer.Deserialize<Dictionary<string, JsonDocument>>(item.ConfigData);
    if (res == null) return null;

    return res[section];
  }

  public async Task<List<ModuleConfigDto>> GetModuleConfiguration(string moduleId, string tenantId)
  {
    var res = new List<ModuleConfigDto>();

    // Fetch configuration settings from the database
    List<ConfigSetting> configSettings = await _dbContext.ConfigSettings
        .Where(cs => cs.ModuleId.ToLower() == moduleId.ToLower() && cs.TenantId.Equals(Guid.Parse(tenantId)) && !string.IsNullOrWhiteSpace(cs.ModuleConfig))
        .ToListAsync();

    // Return empty result if no configurations found
    if (!configSettings.Any())
    {
      return res;
    }

    // Extract and parse uiInformation from ConfigData
    res = configSettings
        .Select(cs =>
        {
          string? uiInformation = string.Empty;
          if (!string.IsNullOrEmpty(cs.ConfigData) && isValidJson(cs.ConfigData))
          {
            using (JsonDocument doc = JsonDocument.Parse(cs.ConfigData))
            {
              JsonElement root = doc.RootElement;
              if (root.TryGetProperty(ADAPTER, out JsonElement adapterElement) && adapterElement.TryGetProperty(UI_INFORMATION, out JsonElement UiElement))
              {
                uiInformation = UiElement.ToString();
              }
            }
          }

          // Create JsonObject with required fields
          return new ModuleConfigDto
          {
            ArchiveRouteParameters = cs.ModuleConfig!,
            AdapterType = cs.AdapterType,
            UIInformation = uiInformation,
          };
        })
        .ToList();

    return res;
  }

  #endregion
  /// <summary>
  /// Validate Given Json String
  /// </summary>
  /// <param name="jsonData"></param>
  /// <returns></returns>
  private bool isValidJson(string jsonData)
  {
    try
    {
      // Try to parse the JSON string
      using (JsonDocument doc = JsonDocument.Parse(jsonData))
      {
        return true; // Successfully parsed, valid JSON
      }
    }
    catch (JsonException)
    {
      return false; // Parsing failed, invalid JSON
    }
  }

  private ConfigSetting? Get(string moduleId, string tenantId, string? moduleConfig)
  {
    var tenantGuid = Guid.Parse(tenantId);
    var configSettings = _dbContext.ConfigSettings
                           .Where(c => c.ModuleId.ToLower() == moduleId.ToLower() &&
                                       c.TenantId == tenantGuid)
                           .ToList(); // Execute query to fetch data
    //Validation for case sensitivity in route parameters.
    return configSettings.Find(c =>
            PayloadParserHelper.CaseInsensitiveEquals(moduleConfig, c.ModuleConfig));
  }

  private async Task Delete(ConfigSetting item)
  {
    _dbContext.ConfigSettings.Remove(item);
    await _dbContext.SaveChangesAsync(CancellationToken.None);
  }

  private static ModuleConfig? MapRecord(ConfigSetting record)
  {
    var mc = new ModuleConfig
    {
      Identifier = record.Identifier,
      AdapterType = record.AdapterType,

      ModuleId = record.ModuleId,
      Settings = JsonSerializer.Deserialize<Dictionary<string, JsonDocument>>(record.ConfigData)
    };

    return mc;
  }

  private JToken? GetJToken(string? moduleConfig)
  {
    if (string.IsNullOrWhiteSpace(moduleConfig))
    {
      return null;
    }

    return JToken.Parse(moduleConfig);
  }

}
