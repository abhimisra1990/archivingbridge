// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Database.EfHelpers.Configuration;
using Bosch.Nexeed.ArchivingBridge.Abstraction;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Configuration;

public class DatasourceInfo : ConfigurationDbSettings, IDataSourceInfo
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

  public string TableSpaceName
  {
    get => Get(nameof(TableSpaceName));
    set => Set(nameof(TableSpaceName), value);
  }

  /// <inheritdoc />
  public DatasourceInfo() : base(string.Empty)
  { }

  /// <inheritdoc />
  protected DatasourceInfo(string minimumConnectionString, string? additionalPlaceholderSplitter = null) : base(minimumConnectionString, additionalPlaceholderSplitter) { }

  public string GetTableSpace()
  {
    return TableSpaceName;
  }
}
