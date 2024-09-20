// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text;
using Bosch.Foundation.Abstractions;
using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;
using Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bosch.Nexeed.ArchivingBridge.Messaging;

public class MessageSubscriber : MessageHandlerBase, IMessageSubscriber
{
  private readonly ISubscriber<ArchivingExportRequest> _exportRequestSubscriber;
  private readonly ISubscriber<ImportCompleteNotification> _importCompleteSubscriber;
  private readonly IMessagePublisher _publisher;
  private readonly IMediator _mediator;
  private readonly ICorrelationIdAccessor _correlationIdAccessor;

  public MessageSubscriber(ILogger<MessageSubscriber> logger,
    IConnector connector,
    ISubscriber<ArchivingExportRequest> exportRequestSubscriber,
    ISubscriber<ImportCompleteNotification> importCompleteSubscriber,
    IMessagePublisher publisher,
    IMediator mediator,
    ICorrelationIdAccessor correlationIdAccessor,
    IOptions<MessageTopicConfig> options) : base(logger, connector, options)
  {
    _exportRequestSubscriber = exportRequestSubscriber;
    _importCompleteSubscriber = importCompleteSubscriber;
    _publisher = publisher;
    _mediator = mediator;
    _correlationIdAccessor = correlationIdAccessor;
  }

  private async Task SubscribeMessageReceivedEvents()
  {
    Console.WriteLine("In SubscribeMessageReceivedEvents...");
    _exportRequestSubscriber.MessageReceived += ExportRequestMessageHandler;

    _importCompleteSubscriber.MessageReceived += ImportCompleteNotificationHandler;

    await _exportRequestSubscriber.ConnectAsync();

    await _exportRequestSubscriber.SubscribeAsync(_topicDefinitions.ArchivingRequest);
  }

  private async Task UnsubscribeMessageReceivedEvents()
  {
    await _exportRequestSubscriber.UnsubscribeAsync(_topicDefinitions.ArchivingRequest);

    _exportRequestSubscriber.MessageReceived -= ExportRequestMessageHandler;

    _importCompleteSubscriber.MessageReceived -= ImportCompleteNotificationHandler;
  }

  private void ImportCompleteNotificationHandler(object? sender, MessageTransaction<ImportCompleteNotification> e)
  {
    _logger.LogInformation("Received 'ImportCompleteNotification' message [ {msgId} ].", e.Message.MsgId);
  }

  private async void ExportRequestMessageHandler(object? sender, MessageTransaction<ArchivingExportRequest> e)
  {
    Console.WriteLine("ExportRequestMessageHandler : started...");
    _logger.LogInformation("Received 'ExportRequest' message [ {msgId} ].", e.Message.MsgId);

    _correlationIdAccessor.SetId(e.Message.CorrelationId, _logger);

    // TODO: Add message to an internal queue and create a defined number of worker threads!!!



    //var topic = $"nx-archiving-acks.{e.Message.MsgSender}.{response.ContentId}";
    var topic = new StringBuilder(_topicDefinitions.ArchivingRequestAckFormat).Replace("{{sender}}", e.Message.MsgSender)
                                                                              .Replace("{{contentId}}", e.Message.ContentId)
                                                                              .ToString();

    var workItem = new WorkItem<ArchivingExportRequest>(e.Message, e.TransactionId)
    {
      ResponseTopic = topic
    };

    // ### Process message
    var res = await _mediator.Send(new ExportMessageProcessingRequest
    {
      Source = workItem

    });


    if (res.ErrorCode != ResponseCodes.Accepted)
    {
      // ### Send NOK response message
      await AcknowledgeExportRequest(workItem);

      //var response = e.Message.Acknowledgement();


      //response.AckCode = ResponseCodes.Failed;
      //response.SetError(res.ErrorCode, res.Message);

      //// ### Commit message to underlying messaging system
      //_exportRequestSubscriber.Acknowledge(e.TransactionId);

      //// ### Send NOK response message
      //await PublishResponse(response, topic);
    }

    //try
    //{
    //  // ### Eval processing result
    //  if (res.ErrorCode == ResponseCodes.Success) // SUCCEEDED
    //  {
    //    response.AckCode = ResponseCodes.Success;
    //    response.PayLoad = new MessagePayload();
    //  }
    //  else // FAILED
    //  {
    //    response.AckCode = ResponseCodes.Failed;
    //    response.SetError(res.ErrorCode, res.Message);
    //  }

    //}
    //catch (Exception ex)
    //{
    //  _logger.LogError(ex, ex.Message);

    //  response.AckCode = ResponseCodes.InternalError;
    //}
    //finally
    //{
    //  // ### Commit message to underlying messaging system
    //  _exportRequestSubscriber.Acknowledge(e.TransactionId);
    //}
    //  // ### Finally send response message
    //await PublishResponse(response, topic);
  }


  #region IMessageSubscriber Members

  /// <inheritdoc />
  public override async Task StartAsync()
  {
    await SubscribeMessageReceivedEvents();

    await base.StartAsync();
  }

  /// <inheritdoc />
  public override async Task StopAsync()
  {
    //await _exportRequestSubscriber.DetachSubscriptionHandler();
    //await _importCompleteSubscriber.DetachSubscriptionHandler();

    await UnsubscribeMessageReceivedEvents();

    await base.StopAsync();
  }

  /// <inheritdoc />
  public async Task<bool> AcknowledgeExportRequest(WorkItem<ArchivingExportRequest> item)
  {
    try
    {
      var response = item.Context.Acknowledgement();


      // ### Eval processing result
      if (item.Result!.ErrorCode == ResponseCodes.Success) // SUCCEEDED
      {
        response.AckCode = ResponseCodes.Success;
        response.PayLoad = new MessagePayload();
      }
      else // FAILED
      {
        response.AckCode = ResponseCodes.Failed;
        response.SetError(item.Result.ErrorCode, item.Result.Message);
      }

      response.MsgTopic = item.ResponseTopic;
      var res = await _publisher.PublishAsync(response, item.ResponseTopic!);
      if (res.ErrorCode != 0)
      {
        _logger.LogWarning("Failed to publish acknowledge message for export request [ {msgId} ] ", response.MsgId);
      }
      else
      {
        _logger.LogInformation("Successfully published acknowledge message for export request [ {msgId} ] ", response.MsgId);
      }
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error Occured on  MessageSubscriber: AcknowledgeExportRequest: {ex.Message}");
      return false;
    }
    finally
    {
      _exportRequestSubscriber.Acknowledge(item.TransactionId);
    }

    return true;
  }

  #endregion

  //private async Task PublishResponse(ArchivingExportAck response, string topic)
  //{
  //  try
  //  {
  //    response.MsgTopic = topic;
  //    var res = await _publisher.PublishAsync(response, topic);
  //    if (res.ErrorCode != 0)
  //    {
  //      _logger.LogWarning("Failed to publish acknowledge message for export request [ {msgId} ] ", response.MsgId);
  //    }
  //    else
  //    {
  //      _logger.LogInformation("Successfully published acknowledge message for export request [ {msgId} ] ", response.MsgId);
  //    }
  //  }
  //  catch (Exception ex)
  //  {
  //    _logger.LogError(ex, ex.Message);
  //  }

  //}

}
