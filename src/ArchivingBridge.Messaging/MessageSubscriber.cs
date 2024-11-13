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

/// <summary>
/// Represents a message subscriber for archiving bridge.
/// </summary>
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

  /// <summary>
  /// Subscribes to the message received events.
  /// </summary>
  private async Task SubscribeMessageReceivedEvents()
  {
    _exportRequestSubscriber.MessageReceived += ExportRequestMessageHandler;

    _importCompleteSubscriber.MessageReceived += ImportCompleteNotificationHandler;

    await _exportRequestSubscriber.ConnectAsync();

    await _exportRequestSubscriber.SubscribeAsync(_topicDefinitions.ArchivingRequest);
  }

  /// <summary>
  /// Unsubscribes from the message received events.
  /// </summary>
  private async Task UnsubscribeMessageReceivedEvents()
  {
    await _exportRequestSubscriber.UnsubscribeAsync(_topicDefinitions.ArchivingRequest);

    _exportRequestSubscriber.MessageReceived -= ExportRequestMessageHandler;

    _importCompleteSubscriber.MessageReceived -= ImportCompleteNotificationHandler;
  }

  /// <summary>
  /// Handles the import complete notification message.
  /// </summary>
  private void ImportCompleteNotificationHandler(object? sender, MessageTransaction<ImportCompleteNotification> e)
  {
    _logger.LogInformation("Received 'ImportCompleteNotification' message [ {msgId} ].", e.Message.MsgId);
  }

  /// <summary>
  /// Handles the export request message.
  /// </summary>
  private async void ExportRequestMessageHandler(object? sender, MessageTransaction<ArchivingExportRequest> e)
  {
    try
    {
      _logger.LogInformation("Received 'ExportRequest' message [ {msgId} ].", e.Message.MsgId);

      var responseKey = string.Empty;
      _correlationIdAccessor.SetId(e.Message.CorrelationId, _logger);

      if (e.Headers?.ContainsKey(MessagingConstants.MSG_RESPONSE_KEY) == true
          && e.Headers[MessagingConstants.MSG_RESPONSE_KEY] is string)
      {
        responseKey = e.Headers[MessagingConstants.MSG_RESPONSE_KEY]?.ToString();
      }
      else
      {
        _logger.LogInformation("ExportRequestMessageHandler topic request ACK");
        responseKey = new StringBuilder(MessagingConstants.TOPIC_REQUEST_ACK).Replace("{{sender}}", e.Message.MsgSender)
          .Replace("{{contentId}}", e.Message.ContentId).ToString();
        _logger.LogInformation("Export Request topic request ACK : " + responseKey);
      }
      var workItem = new WorkItem<ArchivingExportRequest>(e.Message, e.TransactionId)
      {
        ResponseTopic = responseKey
      };

      // ### Process message
      var res = await _mediator.Send(new ExportMessageProcessingRequest
      {
        Source = workItem

      });

      if (res.ErrorCode != ResponseCodes.Accepted)
      {
        await AcknowledgeExportRequest(workItem);
      }
    }
    catch (Exception ex)
    {
      _logger.LogError("'ExportRequest' error message [ {Message} ].", ex.Message);
    }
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

}
