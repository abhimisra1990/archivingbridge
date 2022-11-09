// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

public interface IExportMessageProvider
{
  event EventHandler<ArchivingExportItem> ItemProcessed;
}
