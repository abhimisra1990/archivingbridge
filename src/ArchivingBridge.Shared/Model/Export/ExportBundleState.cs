// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model.Export;

public enum ExportBundleState : short
{
  Initial = 0,
  InProgress = 1,
  Committed = 10,
  Failed = 20
  
}