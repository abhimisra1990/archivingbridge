// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Options;

public class DatasourceOptions
{
  /// <summary>
  /// Callback to configure the EF DbContext.
  /// </summary>
  public Action<DbContextOptionsBuilder>? ConfigureDbContext { get; set; }

  /// <summary>
  /// Callback in DI resolve the EF DbContextOptions. If set, ConfigureDbContext will not be used.
  /// </summary>
  public Action<IServiceProvider, DbContextOptionsBuilder>? ResolveDbContextOptions { get; set; }

  /// <summary>
  /// Gets or sets the default schema.
  /// </summary>
  /// <value>
  /// The default schema.
  /// </value>
  public string DefaultSchema { get; set; } = string.Empty;
}
