// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;

public static class ExportExtensions
{
  public static void AddDataExportHandling(this IServiceCollection services)
  {
    services.AddSingleton<IExportManager, ExportManager>();
  }
}
