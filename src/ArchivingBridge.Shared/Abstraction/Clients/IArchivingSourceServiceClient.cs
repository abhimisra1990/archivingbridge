// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;

public interface IArchivingSourceServiceClient
{
  Task<ProcResult<byte[]>> GetData(string id, SourceModuleConfig smc, string tenantId);
}
