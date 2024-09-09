// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Messaging;

/// <summary>
/// Constants related to messaging in the Archiving Bridge.
/// </summary>
internal static class MessagingConstants
{
  /// <summary>
  /// The default sender for messages.
  /// </summary>
  public const string DEFAULT_SENDER = "nx-archiving-bridge";

  /// <summary>
  /// The key used to retrieve the response message from a message.
  /// </summary>
  public const string MSG_RESPONSE_KEY = "msgResponseKey";
}
