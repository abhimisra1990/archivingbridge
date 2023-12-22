// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Database.EfHelpers.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Configuration;

public class DatasourceInfo : ConfigurationDbSettings
{
  /// <summary>
  /// Gets or sets the migration assembly.
  /// </summary>
  public string MigrationAssembly
  {
    get => Get(nameof(MigrationAssembly));
    set => Set(nameof(MigrationAssembly), value);
  }

  /// <summary>
  /// Gets or sets the name for type initialization.
  /// </summary>   
  public string InitTypeName
  {
    get => Get(nameof(InitTypeName));
    set => Set(nameof(InitTypeName), value);
  }

  /// <inheritdoc />
  public DatasourceInfo() : base(string.Empty)
  { }

  /// <inheritdoc />
  protected DatasourceInfo(string minimumConnectionString, string? additionalPlaceholderSplitter = null) : base(minimumConnectionString, additionalPlaceholderSplitter) { }
}
