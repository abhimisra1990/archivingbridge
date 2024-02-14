// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

public class ExportTransactionItem
{
  public Guid ExportItemId { get; set; }

  public DateTimeOffset CreatedDate { get; set; }

  public string? InstanceId { get; set; } = null!;

  public virtual ExportBufferItem ExportItem { get; set; } = null!;

}
