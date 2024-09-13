// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Extensions;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Extensions;
using Bosch.Nexeed.ArchivingBridge.Contracts;
using Bosch.Nexeed.ArchivingBridge.DataExport;
using Bosch.Nexeed.ArchivingBridge.Services;
using Bosch.Nexeed.ArchivingBridge.Shared;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Bosch.Nexeed.ArchivingBridge.Validation.ModuleConfigValidations;

namespace Bosch.Nexeed.ArchivingBridge.Service.Extensions;

public static class ArchivingAdapterExtensions
{
  public static void AddArchivingSystemAdapters(this IServiceCollection services)
  {
    //services.AddTransient<FilSystemAdapter>()

    services.AddProductionArchiveAdapter();
    services.AddFileSystemAdapter();

    services.AddSingleton<ArchivingAdapterResolver>(serviceProvider => key =>
                                                                       {
                                                                         switch (key.ToLower())
                                                                         {
                                                                           case GlobalConst.SupportedArchivingSystems.ProductionArchive:
                                                                             return serviceProvider.GetService<ProductionArchiveAdapter>()!;
                                                                           case GlobalConst.SupportedArchivingSystems.FileSystem:
                                                                             return serviceProvider.GetService<FileSystemAdapter>()!;

                                                                           default:
                                                                             throw new KeyNotFoundException(); // or maybe return null, up to you
                                                                         }
                                                                       });

    services.AddSingleton<IExportMessageProcessor, ExportMessageProcessor>();
    services.AddSingleton<IExportManager, ExportManager>();

    #region Validations
    services.AddScoped<IConfigValidator, ConfigValidationService>();
    services.AddScoped<IValidationService, ValidationService>();
    services.AddScoped<IDelayProvider, RealDelayProvider>();

    #endregion
  }

}
