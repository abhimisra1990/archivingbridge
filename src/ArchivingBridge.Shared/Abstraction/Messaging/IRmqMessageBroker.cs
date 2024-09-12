// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using RabbitMQ.Client;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

/// <summary>
/// Represents an interface for a message broker.
/// </summary>
public interface IRmqMessageBroker
{
  /// <summary>
  /// Initializes the message broker.
  /// </summary>
  /// <returns>A task representing the asynchronous operation.</returns>
  Task<MessagingResult> Init();

  /// <summary>
  /// Gets the connection to the message broker.
  /// </summary>
  /// <returns>A task representing the asynchronous operation.</returns>
  Task<IConnection> GetConnection();
}
