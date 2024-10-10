// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations.Schema;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

public class ExportBufferItem
{
  public Guid Identifier { get; set; }
  public Guid ConfigKey { get; set; }

  public string ContentId { get; set; } = null!;
  [Column(TypeName = "BLOB")]
  public byte[]? ContentData { get; set; }
  public string? ContentMetaInfo { get; set; }
  public string ContentType { get; set; } = string.Empty;
  public string? ContentHash { get; set; }

  public short ArchivingState { get; set; }
  public DateTimeOffset? ArchivingDate { get; set; }

  public DateTimeOffset LastChanged { get; set; }
  public short? RetryCount { get; set; }
  public string? LastMessage { get; set; }

  public Guid? BundleId { get; set; }

  public string? CustomData { get; set; } = null;

  public virtual ExportTransactionItem? ExportTrxItem { get; set; }

  public ExportBundle? Bundle { get; set; } = null;
}
