// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using System.Text.Json.Nodes;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;

public interface IConfigDataRepo
{
  Task<ModuleConfig?> Read(Guid identifier);

  Task<ModuleConfig?> Read(string moduleId, string tenantId);

  Task<JsonDocument?> ReadSection(Guid identifier, string section);

  Task<List<ModuleConfig?>> ReadAll();
  Task<List<ModuleConfig>> ReadModuleConfig(string moduleId, string tenantId);
  Task<Guid> Create(ModuleConfig config, string tenantId);

  Task<bool> Update(ModuleConfig config, string tenantId);

  Task<bool> Delete(Guid identifier);

  Task<bool> Delete(string moduleId, string tenantId);

  Task<bool> UpdateSetting(Guid identifier, string section, JsonDocument content);

  Task<bool> DeleteSetting(string moduleId, string key, string tenantId);

  Task<List<JsonObject>?> ReadRouteParams(string moduleId, string tenantId);
}
