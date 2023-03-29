// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

[TypedEntity("urn:bosch:nexeed:archiving:export:error-payload:v1")]
public class ArchivingErrorPayload : MessagePayload
{
  [JsonProperty("error")]
  public ErrorDetail? Error { get; set; }
}

public class ErrorDetail
{
  [JsonProperty("code")]
  public int Code { get; set; }

  [JsonProperty("description")]
  public string? Description { get; set; }
}