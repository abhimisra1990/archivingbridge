// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Foundation.Messaging.RabbitMQ.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;

/// <summary>
/// Represents the configuration for messaging in the Archiving Bridge.
/// </summary>
public class MessagingConfiguration
{
  /// <summary>
  /// Gets or sets the RabbitMQ connector configuration.
  /// </summary>
  public RabbitMqConfiguration? Connector { get; set; }

  /// <summary>
  /// Gets or sets the RabbitMQ publisher configuration.
  /// </summary>
  public RabbitMqPublisherConfiguration? Publisher { get; set; }

  /// <summary>
  /// Gets or sets the RabbitMQ subscriber configuration.
  /// </summary>
  public RabbitMqSubscriberConfiguration? Subscriber { get; set; }

  /// <summary>
  /// Gets or sets the message provider configuration.
  /// </summary>
  public MessageProviderConfiguration? MessageProvider { get; set; }

  /// <summary>
  /// Gets or sets the custom parameters configuration.
  /// </summary>
  public CustomParametersConfiguration? CustomParameters { get; set; }

  /// <summary>
  /// Gets or sets the list of exchanges.
  /// </summary>
  public IEnumerable<Exchange>? Exchanges { get; set; }

  /// <summary>
  /// Gets or sets the list of queues.
  /// </summary>
  public IEnumerable<RmqQueue>? Queues { get; set; }

}
