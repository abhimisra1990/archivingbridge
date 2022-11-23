// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ExportMessageProvider : IExportMessageProvider
{
  /// <inheritdoc />
  public event EventHandler<ExportNotification>? ItemProcessed;
}