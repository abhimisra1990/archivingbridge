// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Options;

public class ExportBufferOptions : DatasourceOptions
{
  /// <summary>
  /// Gets or sets the user table configuration.
  /// </summary>
  public DbTableConfig ExportBufferData { get; set; } = new("ABR_EXP_BUFFER");

  public DbTableConfig ExportTransactions { get; set; } = new("ABR_EXP_TRANSACTIONS");
}
