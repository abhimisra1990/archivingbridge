// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

/// <summary>
/// Message definition for archiving request acknowledgements.
/// </summary>
[TypedEntity("urn:bosch:nexeed:archiving:export:acknowledgement:v1")]
public class ArchivingExportAck : ArchivingExportMsgBase
{
  /// <summary>
  /// Gets or sets the acknowledgement (response) code.
  /// </summary>
  [Required]
  [JsonProperty("ackCode")]
  public int AckCode { get; set; }
}
