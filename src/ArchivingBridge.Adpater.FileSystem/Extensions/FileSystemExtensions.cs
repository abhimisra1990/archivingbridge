// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Extensions;

public static class FileSystemExtensions
{
  public static IServiceCollection AddFileSystemAdapter(this IServiceCollection services)
  {
    services.AddTransient<FileSystemAdapter>();

    return services;
  }
}