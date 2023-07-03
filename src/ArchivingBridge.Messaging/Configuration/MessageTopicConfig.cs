// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;

/// <summary>
/// Configuration structure definition for message related topic settings.
/// </summary>
public class MessageTopicConfig
{
  #region Constants

  public const string TOPIC_REQUESTS = "nx-archiving-requests.#";
  public const string TOPIC_REQUEST_ACK = "nx-archiving-acks.{{sender}}.{{contentId}}";

  #endregion

  /// <summary>
  /// Gets or sets the topic for archiving request.
  /// </summary>
  /// <remarks>
  /// Default: nx-archiving-requests.#
  /// </remarks>
  public string ArchivingRequest { get; set; }

  /// <summary>
  /// Gets or sets the topic format for archiving request acknowledgments.
  /// </summary>
  /// <remarks>
  /// Default: nx-archiving-acks.{{sender}}.{{contentId}}
  /// </remarks>
  public string ArchivingRequestAckFormat { get; set; }

  /// <summary>
  /// Initializes a new instance of type <see cref="MessageTopicConfig"/>.
  /// </summary>
  public MessageTopicConfig()
  {
    ArchivingRequest = TOPIC_REQUESTS;
    ArchivingRequestAckFormat = TOPIC_REQUEST_ACK;
  }
  
}