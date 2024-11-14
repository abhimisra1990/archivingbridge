// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Foundation.Messaging.RabbitMQ.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

/// <summary>
/// Represents an exchange in RabbitMQ.
/// </summary>
public class Exchange
{
  /// <summary>
  /// Gets or sets a value indicating whether the exchange is automatically deleted when no longer in use.
  /// </summary>
  public bool AutoDelete { get; set; } = false;

  /// <summary>
  /// Gets or sets the name of the exchange.
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// Gets or sets the list of exchanges to which this exchange is bound.
  /// </summary>
  public List<ExchangeBinding>? BindToExchanges { get; set; }

  /// <summary>
  /// Gets or sets the type of the exchange.
  /// </summary>
  public string Type { get; set; } = "topic";

  /// <summary>
  /// Gets or sets a value indicating whether the exchange is durable and will survive a broker restart.
  /// </summary>
  public bool IsDurable { get; set; } = true;
}
