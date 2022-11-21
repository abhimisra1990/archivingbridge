// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

public interface IExportMessageProvider
{
  event EventHandler<ExportNotification> ItemProcessed;
}
