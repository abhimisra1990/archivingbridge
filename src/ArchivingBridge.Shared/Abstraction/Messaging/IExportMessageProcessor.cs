// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Model;
using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

public interface IExportMessageProcessor
{
  event EventHandler<ExportNotification> ItemProcessed;

  bool Configure(List<ModuleDefinition> moduleDefinitions);

  Task<ProcResult> ProcessRequestAsync (ArchivingExportRequest request);
}
