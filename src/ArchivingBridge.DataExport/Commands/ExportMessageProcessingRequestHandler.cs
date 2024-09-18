// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportMessageProcessingRequestHandler : CommandHandlerBase, IRequestHandler<ExportMessageProcessingRequest, ProcResult>
{
  private readonly IExportMessageProcessor _exportMessageProcessor;

  public ExportMessageProcessingRequestHandler(ILogger<ExportMessageProcessingRequestHandler> logger, IExportMessageProcessor exportMessageProcessor) : base(logger)
  {
    _exportMessageProcessor = exportMessageProcessor;
  }

  /// <inheritdoc />
  public async Task<ProcResult> Handle(ExportMessageProcessingRequest request, CancellationToken cancellationToken)
  {
    Console.WriteLine("exportMessageprrocessingRequestHandler..... - " + request.Source);
    var result = new ProcResult();
    try
    {
      result = await _exportMessageProcessor.ProcessRequestAsync(request.Source!);
    }
    catch (Exception ex)
    {
      Console.WriteLine("ExportMessageProcessingRequestHandler.cs : Handle: " + ex.Message);
      _logger.LogError(ex, $"Error occurred in ExportMessageProcessingRequestHandler.cs : Handle: {ex.Message}");

      result.Update(ResponseCodes.InternalError, "There was an internal processing error. Please check the appropriate log for detailed information.");
    }

    // Set final processing result to current "WorkItem"
    request.Source!.Result = result;

    return result;
  }
}
