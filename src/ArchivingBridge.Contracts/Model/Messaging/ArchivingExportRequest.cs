// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Bosch.Foundation.Messaging.Shared.Model;
using Newtonsoft.Json;

namespace ArchivingBridge.Contracts.Model.Messaging;

public class ArchivingExportRequest : Message
{
  /// <summary>
  /// Gets or sets the identifier of the owning tenant.
  /// </summary>
  [StringLength(GlobalConst.ValueDefaults.GuidLength, ErrorMessage = GlobalConst.ErrorMessages.GuidValExpected)]
  [Required]
  [JsonProperty("ownerId")]
  public string OwnerId { get; set; }

  /// <summary>
  /// Gets or sets the (unique) identifier of source repository item that is intended to be archived.
  /// </summary>
  [StringLength(GlobalConst.ValueDefaults.GuidLength, ErrorMessage = GlobalConst.ErrorMessages.GuidValExpected)]
  [Required]
  [JsonProperty("contentId")]
  public string ContentId { get; set; }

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
