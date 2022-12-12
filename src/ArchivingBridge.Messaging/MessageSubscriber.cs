// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Foundation.Messaging.SubscriptionHandler.Extensions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Messaging;

public class MessageSubscriber : MessageHandlerBase, IMessageSubscriber
{
  private readonly ISubscriber<ArchivingExportRequest> _exportRequestSubscriber;
  private readonly ISubscriber<ImportCompleteNotification> _importCompleteSubscriber;
  private readonly IMessagePublisher _publisher;
  private readonly IMediator _mediator;

  public MessageSubscriber(ILogger<MessageSubscriber> logger, 
    IConnector connector, 
    ISubscriber<ArchivingExportRequest> exportRequestSubscriber, 
    ISubscriber<ImportCompleteNotification> importCompleteSubscriber, IMessagePublisher publisher, IMediator mediator) : base (logger, connector)
  {
    _exportRequestSubscriber = exportRequestSubscriber;
    _importCompleteSubscriber = importCompleteSubscriber;
    _publisher = publisher;
    _mediator = mediator;
  }
  
  private void SubscribeMessageReceivedEvents()
  {
    _exportRequestSubscriber.MessageReceived += ExportRequestMessageHandler;
    _importCompleteSubscriber.MessageReceived += ImportCompleteNotificationHandler;
  }

  private void UnsubscribeMessageReceivedEvents()
  {
    _exportRequestSubscriber.MessageReceived -= ExportRequestMessageHandler;
    _importCompleteSubscriber.MessageReceived -= ImportCompleteNotificationHandler;
  }

  private void ImportCompleteNotificationHandler(object? sender, MessageTransaction<ImportCompleteNotification> e)
  {
    _logger.LogInformation("Received 'ImportCompleteNotification' message [ {msgId} ].", e.Message.MsgId);
  }

  private void ExportRequestMessageHandler(object? sender, MessageTransaction<ArchivingExportRequest> e)
  {
    _logger.LogInformation("Received 'ExportRequest' message [ {msgId} ].", e.Message.MsgId);


    // TODO: Add message to an internal queue and create a defined number of worker threads!!!

    var res = _mediator.Send(new ExportMessageProcessingRequest
    {
      Message = e.Message
    }).GetAwaiter().GetResult();

    if (res.ErrorCode == 0)
    {
      _exportRequestSubscriber.Acknowledge(e.TransactionId);

      
      
    }
    //_exportRequestSubscriber.Acknowledge()
  }


  #region IMessageSubscriber Members

  /// <inheritdoc />
  public override async Task StartAsync()
  {
    //await _exportRequestSubscriber.AttachSubscriptionHandler();
    //await _importCompleteSubscriber.AttachSubscriptionHandler();

    SubscribeMessageReceivedEvents();
    
    await base.StartAsync();
  }

  /// <inheritdoc />
  public override async Task StopAsync ()
  {
    //await _exportRequestSubscriber.DetachSubscriptionHandler();
    //await _importCompleteSubscriber.DetachSubscriptionHandler();

    UnsubscribeMessageReceivedEvents();

    await base.StopAsync();
  }


  #endregion
}