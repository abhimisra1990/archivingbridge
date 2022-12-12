// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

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
