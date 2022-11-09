// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Options;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Options;

public class ImportBufferOptions : DatasourceOptions
{
  /// <summary>
  /// Gets or sets the user table configuration.
  /// </summary>
  public DbTableConfig ImportBufferData { get; set; } = new("ABR_IMP_BUFFER");

  public DbTableConfig ImportOrders { get; set; } = new("ABR_IMP_ORDERS");

}
