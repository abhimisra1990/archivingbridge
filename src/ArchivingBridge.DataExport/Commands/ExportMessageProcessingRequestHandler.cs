// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportMessageProcessingRequestHandler : CommandHandlerBase, IRequestHandler<ExportMessageProcessingRequest, ProcResult>
{
  private readonly IExportMessageProcessor _exportMessageProcessor;

  public ExportMessageProcessingRequestHandler(ILogger<ExportMessageProcessingRequestHandler> logger,
    IExportMessageProcessor exportMessageProcessor,
    IExportBufferRepo exportBufferRepo) : base(logger, exportBufferRepo)
  {
    _exportMessageProcessor = exportMessageProcessor;
  }

  /// <inheritdoc />
  public async Task<ProcResult> Handle(ExportMessageProcessingRequest request, CancellationToken cancellationToken)
  {
    return await _exportMessageProcessor.ProcessRequestAsync(request.Message);
  }
}