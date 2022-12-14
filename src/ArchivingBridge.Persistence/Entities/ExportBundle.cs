// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

public class ExportBundle
{
  public ExportBundle()
  {
    //BufferItems = new HashSet<ExportBufferItem>();
  }

  public Guid Identifier { get; set; }

  public short ProcState { get; set; }

  public DateTimeOffset LastChanged { get; set; }

  public DateTimeOffset DateCreated { get; set; }

  public string? CustomData { get; set; } = null;

  public ICollection<ExportBufferItem>? BufferItems { get; set; } = null;
}