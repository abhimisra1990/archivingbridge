// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;

/// <summary>
/// Configuration structure definition for message related topic settings.
/// </summary>
public class MessageTopicConfig
{
  #region Constants

  public const string TOPIC_REQUESTS = "archiving.request";
  #endregion

  /// <summary>
  /// Gets or sets the topic for archiving request.
  /// </summary>
  /// <remarks>
  /// Default: archiving.request
  /// </remarks>
  public string ArchivingRequest { get; set; }

  /// <summary>
  /// Initializes a new instance of type <see cref="MessageTopicConfig"/>.
  /// </summary>
  public MessageTopicConfig()
  {
    ArchivingRequest = TOPIC_REQUESTS;
  }

  /// <summary>
  /// Gets or sets the topic for archiving request.
  /// </summary>
  /// <remarks>
  /// Default: archiving.request
  /// </remarks>
  public string GetArchivingRequestTopic()
  {
    return ArchivingRequest;
  }

  /// <summary>
  /// Sets the topic for archiving request.
  /// </summary>
  /// <param name="topic">The topic for archiving request.</param>
  public void SetArchivingRequestTopic(string topic)
  {
    ArchivingRequest = topic;
  }
}
