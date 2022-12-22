// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Bosch.Foundation.Messaging.Shared;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

[TypedEntity("urn:bosch:nexeed:archiving:export:request:v1")]
public class ArchivingExportRequest : ArchvingExportMsgBase
{
  /// <summary>
  /// Gets or sets the type of the related archiving repository.
  /// </summary>
  /// <remarks>
  /// Currently supported: application/zip
  /// </remarks>
  [Required]
  [JsonProperty("contentType")]
  public SupportedContentTypes ContentType { get; set; }
}


public enum SupportedContentTypes
{
  Zip
}
