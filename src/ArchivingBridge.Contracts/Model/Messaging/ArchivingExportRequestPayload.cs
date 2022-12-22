// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using ArchivingBridge.Contracts;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

[TypedEntity("urn:bosch:nexeed:archiving:export:request-payload:v1")]
public class ArchivingExportRequestPayload : MessagePayload
{
  [Required]
  [JsonProperty("contentInfo")]
  public ContentInfoItem ContentInfo { get; set; }
}

public class ContentInfoItem
{
  /// <summary>
  /// Gets or sets the source description of the related archiving repo.
  /// </summary>
  /// <remarks>
  /// Value will be sued to create and/or identify the root structure or entry point for each target archiving storage (e.g. directory structure, database table, ...)
  /// </remarks>
  [StringLength(100, ErrorMessage = GlobalConst.ErrorMessages.MaxValueLength)]
  [Required]
  [JsonProperty("source")]
  public string Source { get; set; }
  
  /// <summary>
  /// Gets or sets the hash value that was generated on the related archiving repository item.
  /// </summary>
  [Required]
  [JsonProperty("contentHash")]
  public string ContentHash { get; set; }

  [Required]
  [JsonProperty("metaInfoItems")]
  public Dictionary<string, object> MetaInfoItems { get; set; }
}