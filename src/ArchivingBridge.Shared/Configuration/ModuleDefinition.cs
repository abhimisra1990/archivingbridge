// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.Configuration;

public class ModuleDefinition
{
  public Guid ConfigKey { get; set; }

  public string ModuleId { get; set; } = string.Empty;

  public string TenantId { get; set; } = string.Empty;

  public SourceModuleConfig? Source { get; set; }

  public ContentDataConfig? ContentValidation { get; set; }

  public JToken? RouteParams { get; set; }
}
