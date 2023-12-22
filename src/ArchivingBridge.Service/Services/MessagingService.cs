// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

namespace Bosch.Nexeed.ArchivingBridge.Services;

public class MessagingService : IHostedService
{
  private readonly ILogger<MessagingService> _logger;
  private readonly IMessageSubscriber _subscriber;
  private readonly IMessagePublisher _publisher;

  public MessagingService(ILogger<MessagingService> logger, IMessageSubscriber subscriber, IMessagePublisher publisher)
  {
    _logger = logger;
    _subscriber = subscriber;
    _publisher = publisher;
  }

  /// <inheritdoc />
  public async Task StartAsync(CancellationToken cancellationToken)
  {
    await _subscriber.StartAsync();
    await _publisher.StartAsync();
    _logger.LogInformation("Started messaging environment.");
  }

  /// <inheritdoc />
  public async Task StopAsync(CancellationToken cancellationToken)
  {
    await _subscriber.StopAsync();
    await _publisher.StopAsync();
    _logger.LogInformation("Stopped messaging environment.");
  }
}
