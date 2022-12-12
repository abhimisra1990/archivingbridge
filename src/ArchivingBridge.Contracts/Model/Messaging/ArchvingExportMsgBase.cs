// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using ArchivingBridge.Contracts;
using Bosch.Foundation.Messaging.Shared.Model;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

public class ArchvingExportMsgBase : Message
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
  [StringLength(GlobalConst.ValueDefaults.IdLength, ErrorMessage = GlobalConst.ErrorMessages.IdValExceeded)]
  [Required]
  [JsonProperty("contentId")]
  public string ContentId { get; set; }
}