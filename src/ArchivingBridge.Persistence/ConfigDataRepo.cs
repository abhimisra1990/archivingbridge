// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Persistence;

public class ConfigDataRepo : DataRepoBase<IConfigSettingsDbContext>, IConfigDataRepo
{
  /// <inheritdoc />
  public ConfigDataRepo(ILogger<ConfigDataRepo> logger, IConfigSettingsDbContext dbContext, ITenantAccessor tenantAccessor, IMapper mapper ) : base(logger, dbContext, tenantAccessor, mapper) { }

  /// <inheritdoc />
  public Task<ModuleConfig> Read(Guid identifier)
  {
    throw new NotImplementedException();
  }

  /// <inheritdoc />
  public async Task<ModuleConfig> Read(string moduleId, string tenantId)
  {
    var item = _dbContext.ConfigSettings.FirstOrDefault(i => i.ModuleId.Equals(moduleId) && i.TenantId.Equals(tenantId));

    if (item == null) return null;

    var mc = new ModuleConfig()
    {
      Identifier = item.Identifier,
      AdapterType = item.AdapterType,
      Id = item.ModuleId
      // TODO: Read settings to dict!
    };

    return mc;
  }

  /// <inheritdoc />
  public Task<List<ModuleConfig>> ReadAll()
  {
    throw new NotImplementedException();
  }

  /// <inheritdoc />
  public async Task<Guid> Create(ModuleConfig config)
  {
    var item = Get(config.Id);
    if (item != null)
    {
      Update(item, config);

      return item.Identifier;
    }

    item = new ConfigSetting() { Identifier = Guid.NewGuid(), AdapterType = config.AdapterType, ConfigData = System.Text.Json.JsonSerializer.Serialize(config.Settings) };

    var res = await _dbContext.ConfigSettings.AddAsync(item);



    return res.Entity.Identifier;
  }

  /// <inheritdoc />
  public Task Update(ModuleConfig config)
  {
    throw new NotImplementedException();
  }

  /// <inheritdoc />
  public Task Delete(Guid identifier)
  {
    throw new NotImplementedException();
  }

  /// <inheritdoc />
  public Task Delete(string moduleId)
  {
    throw new NotImplementedException();
  }

  /// <inheritdoc />
  public Task UpdateSetting(string moduleId, string key, object content)
  {
    throw new NotImplementedException();
  }

  /// <inheritdoc />
  public Task DeleteSetting(string moduleId, string key)
  {
    throw new NotImplementedException();
  }


  private ConfigSetting? Get(string moduleId)
  {
    return _dbContext.ConfigSettings.FirstOrDefault(c => c.ModuleId.Equals(moduleId) && c.TenantId.Equals(_tenantAccessor.TenantId));
  }

  public void Update(ConfigSetting item, ModuleConfig newItem)
  {
    item.AdapterType = newItem.AdapterType;
    item.ConfigData = System.Text.Json.JsonSerializer.Serialize(newItem.Settings);
    _dbContext.ConfigSettings.Update(item);
  }
}
