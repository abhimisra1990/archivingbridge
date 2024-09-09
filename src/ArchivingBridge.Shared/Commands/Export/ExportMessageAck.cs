// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class ExportMessageAck : IRequest<bool>
{
  public WorkItem<ArchivingExportRequest>? Request { get; set; }
}
