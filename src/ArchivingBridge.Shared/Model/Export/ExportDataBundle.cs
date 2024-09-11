// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model.Export;

public class ExportDataBundle
{
  public Guid Identifier { get; set; }

  public ExportBundleState State { get; set; }

  public string? CustomData { get; set; }

  public DateTimeOffset LastChanged { get; set; }

  public DateTimeOffset DateCreated { get; set; }

  public List<ExportDataRecord>? ExportDataRecords { get; set; }
}
