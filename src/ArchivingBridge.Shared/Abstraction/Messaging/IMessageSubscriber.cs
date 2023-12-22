// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Application;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

public interface IMessageSubscriber : IInternalService
{
  Task<bool> AcknowledgeExportRequest(WorkItem<ArchivingExportRequest> item);
}
