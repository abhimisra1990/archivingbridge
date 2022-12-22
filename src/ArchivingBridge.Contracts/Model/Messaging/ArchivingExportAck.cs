// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

[TypedEntity("urn:bosch:nexeed:archiving:export:acknowledgement:v1")]
public class ArchivingExportAck : ArchvingExportMsgBase
{
  [Required]
  [JsonProperty("ackCode")]
  public int AckCode { get; set; }
}