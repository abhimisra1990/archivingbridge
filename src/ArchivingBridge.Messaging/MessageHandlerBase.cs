// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Application;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Messaging;

public class MessageHandlerBase : IInternalService
{
  protected readonly ILogger _logger;
  protected readonly IConnector _connector;

  public MessageHandlerBase(ILogger logger, IConnector connector)
  {
    _logger = logger;
    _connector = connector;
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
    await _connector.DisconnectAsync();
  }
}