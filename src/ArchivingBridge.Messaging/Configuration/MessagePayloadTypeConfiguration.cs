// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

/// <summary>
/// config for message payload type
/// </summary>
public class MessagePayloadTypeConfiguration
{
  /// <summary>
  /// Gets or sets the type of the message payload.
  /// </summary>
  public string? Type { get; set; }

  /// <summary>
  /// Gets or sets the message topic.
  /// </summary>
  public string? MsgTopic { get; set; }

  /// <summary>
  /// Gets or sets the exchange for the message.
  /// </summary>
  public string? Exchange { get; set; }
}
