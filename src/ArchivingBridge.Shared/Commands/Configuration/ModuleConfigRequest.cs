// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Configuration;

public class ModuleConfigRequest : IRequest<ModuleConfig>
{
  public string ModuleId { get; set; } = string.Empty;

  public string TenantId { get; set; } = string.Empty;
}
