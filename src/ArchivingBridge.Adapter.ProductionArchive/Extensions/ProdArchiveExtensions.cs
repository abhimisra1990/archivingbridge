// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Extensions;

public static class ProdArchiveExtensions
{
  public static IServiceCollection AddProductionArchiveAdapter(this IServiceCollection services)
  {
    services.AddTransient<ProductionArchiveAdapter>();

    return services;
  }

}
