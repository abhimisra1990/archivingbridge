// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.OpenId.Authentication.Client;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;

public static class ExportExtensions
{
  public static void AddDataExportHandling(this IServiceCollection services, IConfiguration configuration, ILogger? logger = null)
  {
    services.AddSingleton<ISchemaValidator, MetaDataValidator>();

    services.AddSingleton<IArchivingSourceServiceClient, ArchivingSourceServiceClient>();

    services.AddSingleton<IExportManager, ExportManager>();

    services.AddSingleton<IZipFileValidator, ZipFileValidator>();

    services.AddAuthenticatedHttpClients(configuration, logger);

  }
}
