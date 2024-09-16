// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.TestModels;

[TypedEntity("urn:bosch:nexeed:archiving:export:request:v1")]
public class ExportRequestTestMsg : Message
{
  [JsonProperty("ownerId")]
  public string OwnerId { get; set; } = string.Empty;

  [JsonProperty("contentId")]
  public string ContentId { get; set; } = string.Empty;

  [JsonProperty("contentType")]
  public SupportedContentTypes ContentType { get; set; }

}


[TypedEntity("urn:bosch:nexeed:archiving:export:request-payload:v1")]
public class CustomPayload : MessagePayload
{
  [Required]
  [JsonProperty("contentInfo")]
  public ContentInfoItem? ContentInfo { get; set; }
}
