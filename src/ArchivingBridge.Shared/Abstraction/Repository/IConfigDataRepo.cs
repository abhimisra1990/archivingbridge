// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;

public interface IConfigDataRepo
{
  Task<ModuleConfig?> Read(Guid identifier);

  Task<ModuleConfig?> Read(string moduleId, string tenantId);

  Task<List<ModuleConfig?>> ReadAll();

  Task<Guid> Create(ModuleConfig config);

  Task Update(ModuleConfig config);

  Task Delete(Guid identifier);

  Task Delete(string moduleId);

  Task UpdateSetting(string moduleId, string key, object content);

  Task DeleteSetting(string moduleId, string key);
}
