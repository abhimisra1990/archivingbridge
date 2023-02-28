// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;

public class MessageTopicConfig
{

  public const string TOPIC_REQUESTS = "nx-archiving-requests.#";
  public const string TOPIC_REQUEST_ACK = "nx-archiving-acks.{{sender}}.{{contentId}}";

  public string ArchivingRequest { get; set; }

  public string ArchivingRequestAckFormat { get; set; }

  public MessageTopicConfig()
  {
    ArchivingRequest = TOPIC_REQUESTS;
    ArchivingRequestAckFormat = "";
  }
  //"ArchivingRequest": "nx-archiving-requests.#",
  //"ArchivingRequestAckFormat": "nx-archiving-acks.{{sender}}.{{contentId}}"
}