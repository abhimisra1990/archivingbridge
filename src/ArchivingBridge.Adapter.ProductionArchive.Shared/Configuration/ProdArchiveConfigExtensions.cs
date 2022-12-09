// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Extensions;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;

public static class ProdArchiveConfigExtensions
{
  
  public static ProdArchiveConfig? GetProdArchiveConfig(this ModuleConfig obj)
  {
    return obj.GetConfig<ProdArchiveConfig>(ModuleConfig.Sections.Adapter);
  }
}