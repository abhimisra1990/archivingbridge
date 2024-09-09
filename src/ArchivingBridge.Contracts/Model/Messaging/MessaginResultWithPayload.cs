// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

/// <summary>
/// Represents a messaging result with payload.
/// </summary>
public class MessaginResultWithPayload : MessagingResult
{
  /// <summary>
  /// Gets or sets the payload.
  /// </summary>
  public string Payload { get; set; }
}
