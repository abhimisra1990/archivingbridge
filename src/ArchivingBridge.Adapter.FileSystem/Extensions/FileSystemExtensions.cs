// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Extensions;

public static class FileSystemExtensions
{
  public static IServiceCollection AddFileSystemAdapter(this IServiceCollection services)
  {
    services.AddTransient<FileSystemAdapter>();

    return services;
  }


  /// <summary>
  /// Gets the name of the json attribute.
  /// </summary>
  /// <param name="type">The type.</param>
  /// <param name="propName">Name of the property.</param>
  /// <returns>
  /// the name of the json attribute or <c>null</c> if not found.
  /// </returns>
  public static string? GetJsonAttributeName(this Type type, string propName)
  {
    var jsonAttribute = type.GetProperty(propName)?.GetCustomAttribute<JsonPropertyNameAttribute>();

    return jsonAttribute?.Name;
  }
}
