// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

public class ArchivingExportAck : ArchvingExportMsgBase
{
  [Required]
  [JsonProperty("ackCode")]
  public int AckCode { get; set; }
}