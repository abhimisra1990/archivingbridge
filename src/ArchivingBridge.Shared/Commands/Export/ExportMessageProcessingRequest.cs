// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class ExportMessageProcessingRequest : IRequest<ProcResult>
{
  public ArchivingExportRequest Message { get; set; }
}