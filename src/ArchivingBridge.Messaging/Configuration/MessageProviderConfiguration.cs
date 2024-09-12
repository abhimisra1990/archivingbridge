// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

/// <summary>
/// Represents the configuration for a message provider.
/// </summary>
public class MessageProviderConfiguration
{
  /// <summary>
  /// Gets or sets the message sender.
  /// </summary>
  public string? MessageSender { get; set; }

  /// <summary>
  /// Gets or sets the message payload types.
  /// </summary>
  public IEnumerable<MessagePayloadTypeConfiguration>? MessagePayloadTypes { get; set; }
}
