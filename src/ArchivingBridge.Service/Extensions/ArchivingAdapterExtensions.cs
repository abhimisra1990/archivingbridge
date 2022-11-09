// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using ArchivingBridge.Contracts;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;

namespace ArchivingBridge.Service.Extensions;

public static class ArchivingAdapterExtensions
{
  public static void AddSupportedArchiveSystemAdapters(this IServiceCollection services)
  {
    services.AddTransient<ProductionArchiveAdapter>();
    //services.AddTransient<FilSystemAdapter>()

    services.AddTransient<ArchiveAdapterResolver>(serviceProvider => key =>
                                                                     {
                                                                       switch (key.ToLower())
                                                                       {
                                                                         case GlobalConst.SupportedArchivingSystems.ProductionArchive:
                                                                           return serviceProvider.GetService<ProductionArchiveAdapter>();
                                                                         case GlobalConst.SupportedArchivingSystems.FileSystem:
                                                                           return null;// serviceProvider.GetService<ServiceB>();

                                                                         default:
                                                                           throw new KeyNotFoundException(); // or maybe return null, up to you
                                                                       }
                                                                     });

  }

}
