// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

/// <summary>
/// Message definition type for archiving export requests.
/// </summary>
[TypedEntity("urn:bosch:nexeed:archiving:export:request:v1")]
public class ArchivingExportRequest : ArchivingExportMsgBase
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

/// <summary>
/// Enumeration definition for supported archiving repository types.
/// </summary>
public enum SupportedContentTypes
{
  Zip
}
