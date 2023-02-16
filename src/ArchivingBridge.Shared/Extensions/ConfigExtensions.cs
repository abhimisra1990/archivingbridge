// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Extensions;

public static class ConfigExtensions
{
  public static SourceModuleConfig? GetSourceModuleConfig(this ModuleConfig obj)
  {
    return obj.GetConfig<SourceModuleConfig>(ModuleConfig.Sections.Module);
  }

  //public static ContentDataConfig? GetContentDataConfig(this ModuleConfig obj)
  //{
  //  return obj.GetConfig<ContentDataConfig>(ModuleConfig.Sections.ContentFormat);
  //}

  public static T? GetConfig<T>(this ModuleConfig obj, string section) where T : class
  {
    var raw = obj.Settings?[section];
    if (raw == null) return null;

    return raw.Deserialize<T>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
  }
}