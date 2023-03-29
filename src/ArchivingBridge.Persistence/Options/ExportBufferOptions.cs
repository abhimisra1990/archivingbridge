// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Options;

public class ExportBufferOptions : DatasourceOptions
{
  /// <summary>
  /// Gets or sets the export bundle table configuration.
  /// </summary>
  public DbTableConfig ExportBundles { get; set; } = new("ABR_EXP_BUNDLE");

  /// <summary>
  /// Gets or sets the buffer items table configuration.
  /// </summary>
  public DbTableConfig ExportBufferData { get; set; } = new("ABR_EXP_BUFFER");

  /// <summary>
  /// Gets or sets the export transactions table configuration.
  /// </summary>
  public DbTableConfig ExportTransactions { get; set; } = new("ABR_EXP_TRANSACTIONS");
}
