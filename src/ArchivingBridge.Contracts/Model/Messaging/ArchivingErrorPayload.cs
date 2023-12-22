// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

/// <summary>
/// Payload definition for error response messages.
/// </summary>
[TypedEntity("urn:bosch:nexeed:archiving:error-payload:v1")]
public class ArchivingErrorPayload : MessagePayload
{
  /// <summary>
  /// Gets or sets the error detail information.
  /// </summary>
  [JsonProperty("error")]
  public ErrorDetail? Error { get; set; }
}

/// <summary>
/// ErrorDetail structure definition.
/// </summary>
[TypedEntity("urn:bosch:nexeed:archiving:error-detail:v1")]
public class ErrorDetail
{
  /// <summary>
  /// Gets or sets the error code.
  /// </summary>
  [JsonProperty("code")]
  public int Code { get; set; }

  /// <summary>
  /// Gets or sets the error description text.
  /// </summary>
  [JsonProperty("description")]
  public string? Description { get; set; }
}
