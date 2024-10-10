// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model.Export;

public class ExportDataRecord
{
  public Guid Identifier { get; set; }
  public Guid ConfigKey { get; set; }
  public string ContentId { get; set; } = string.Empty;
  public byte[]? ContentData { get; set; }
  public string? ContentMetaInfo { get; set; }
  public string ContentType { get; set; } = string.Empty;
  public string? ContentHash { get; set; }
  public short ArchivingState { get; set; }
  public DateTimeOffset? ArchivingDate { get; set; }
  public DateTimeOffset? LastChanged { get; set; }
  public short? RetryCount { get; set; }
  public string? LastMessage { get; set; }

  public string? CustomData { get; set; } = null;
}
