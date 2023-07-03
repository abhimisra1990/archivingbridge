// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class RepoDataDownload : IRequest<ProcResult<byte[]>>
{
  public string Id { get; set; }
  
  public SourceModuleConfig ClientConfig { get; set; }
  
  public string TenantId { get; set; }
}