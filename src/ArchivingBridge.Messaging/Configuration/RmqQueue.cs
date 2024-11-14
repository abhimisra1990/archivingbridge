// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Foundation.Messaging.RabbitMQ.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

/// <summary>
/// Represents a queue configuration for messaging.
/// </summary>
public class RmqQueue
{
  /// <summary>
  /// Gets or sets the name of the queue.
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the queue is durable.
  /// </summary>
  public bool IsDurable { get; set; } = true;

  /// <summary>
  /// Gets or sets a value indicating whether the queue should be automatically deleted when there are no more consumers.
  /// </summary>
  public bool AutoDelete { get; set; } = false;

  /// <summary>
  /// Gets or sets a value indicating whether the queue is exclusive to the connection that declared it.
  /// </summary>
  public bool IsExclusive { get; set; } = false;

  /// <summary>
  /// Gets or sets the list of exchange bindings for the queue.
  /// </summary>
  public List<ExchangeBinding>? BindToExchanges { get; set; }
}
