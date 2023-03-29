// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bosch.Nexeed.ArchivingBridge.Messaging;

public class MessagePublisher : MessageHandlerBase, IMessagePublisher
{
  private readonly IPublisher _publisher;

  public MessagePublisher(ILogger<MessagePublisher> logger, 
    IConnector connector, 
    IPublisher publisher, 
    IOptions<MessageTopicConfig> options) : base(logger, connector, options)
  {
    _publisher = publisher;
  }

  /// <inheritdoc />
  public override async Task StartAsync()
  {
    
    await base.StartAsync();
  }

  /// <inheritdoc />
  public override async Task StopAsync()
  {
    await base.StopAsync();
  }

  /// <inheritdoc />
  public async Task<ProcResult> PublishAsync<T>(T message, string topic, Dictionary<string, object>? headers = null) where T : Message
  {
    var res = await _publisher.PublishAsync(message, topic, headers);
    if (res != null && res.Successful != null)
    {
      if (!res.Successful.Value)
      {
        _logger.LogWarning("Failed to publish message with topic [ {topic} ] and ID [ {id} ]", topic, message.MsgId);
        return new ProcResult()
        {
          ErrorCode = -1
        };
      }
    }

    return new ProcResult();
  }
}