// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model.Export;

public enum ExportState : short
{
  Initial = 0,
  InProgress = 1,
  Pending = 2,
  Committed = 10,
  Failed = 20,
}
