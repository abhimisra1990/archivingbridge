// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Commands;

public class ExportRequestAckHandler : IRequestHandler<ExportMessageAck, bool>
{
  private readonly ILogger<ExportRequestAckHandler> _logger;
  private readonly IMessageSubscriber _messageSubscriber;

  public ExportRequestAckHandler(ILogger<ExportRequestAckHandler> logger, IMessageSubscriber messageSubscriber)
  {
    _logger = logger;
    _messageSubscriber = messageSubscriber;
  }

  /// <inheritdoc />
  public async Task<bool> Handle(ExportMessageAck request, CancellationToken cancellationToken)
  {
    try
    {
      return await _messageSubscriber.AcknowledgeExportRequest(request.Request!);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return false;
  }
}
