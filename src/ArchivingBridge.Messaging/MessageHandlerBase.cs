// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Application;
using Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bosch.Nexeed.ArchivingBridge.Messaging;

public class MessageHandlerBase : IInternalService
{
  protected readonly ILogger _logger;
  protected readonly IConnector _connector;
  protected readonly MessageTopicConfig _topicDefinitions;

  public MessageHandlerBase(ILogger logger, IConnector connector, IOptions<MessageTopicConfig> topicDefinitions)
  {
    _logger = logger;
    _connector = connector;
    _topicDefinitions = topicDefinitions.Value;
  }

  /// <inheritdoc />
  public virtual async Task StartAsync()
  {
    var res = await _connector.ConnectAsync();
    if (res == null || res.Successful == null) return;

    if (res.Successful.Value)
    {
      _logger.LogInformation("Successfully connected to messaging system {host}", _connector.Name);
      return;
    }

    _logger.LogError("Failed to connect to messaging system {host}", _connector.Name);
  }

  /// <inheritdoc />
  public virtual async Task StopAsync()
  {
    var res = await _connector.DisconnectAsync();
    if (res == null || res.Successful == null) 
    {
      _logger.LogError("Failed to disconnect from messaging system {host}", _connector.Name);
      return;
    } 

    if (res.Successful.Value)
    {
      _logger.LogInformation("Successfully disconnected from messaging system {host}", _connector.Name);
      return;
    }
  }
}
