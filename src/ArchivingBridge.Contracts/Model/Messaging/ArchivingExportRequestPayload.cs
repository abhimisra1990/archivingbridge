// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

/// <summary>
/// Payload definition type for archiving export requests.
/// </summary>
[TypedEntity("urn:bosch:nexeed:archiving:export:request-payload:v1")]
public class ArchivingExportRequestPayload : MessagePayload
{
  private const string AERP_PROP_CONTENTINFO = "contentInfo";

  /// <summary>
  /// Gets or sets the module specific meta information structure.
  /// </summary>
  [Required]
  [JsonProperty(AERP_PROP_CONTENTINFO)]
  public ContentInfoItem ContentInfo { get; set; }

  /// <summary>
  /// Creates a new instance of type <see cref="ArchivingExportRequestPayload"/>.
  /// </summary>
  public ArchivingExportRequestPayload()
  {
    ContentInfo ??= new ContentInfoItem();
  }

  /// <summary>
  /// Creates a new instance of type <see cref="ArchivingExportRequestPayload"/>.
  /// </summary>
  /// <param name="payload">The payload object containing custom</param>
  /// <exception cref="ArgumentNullException"></exception>
  public ArchivingExportRequestPayload(Payload payload)
  {
    if (payload == null)
    {
      throw new ArgumentNullException(nameof(payload));
    }

    var jci = payload.Dictionary[AERP_PROP_CONTENTINFO];
    ContentInfo = jci.ToObject<ContentInfoItem>();

    if (ContentInfo == null)
     ContentInfo = new ContentInfoItem();
  }
}

/// <summary>
/// ContentInfoItem class. Defines the essential payload content elements for an a
/// </summary>
[TypedEntity("urn:bosch:nexeed:archiving:export:request:contentinfo:v1")]
public class ContentInfoItem
{
  private const string CII_PROP_SOURCE = "source";
  private const string CII_PROP_CONTENTHASH = "contentHash";
  private const string CII_PROP_METAINFOITEMS = "metaInfoItems";

  /// <summary>
  /// Gets or sets the source description of the related archiving repo.
  /// </summary>
  /// <remarks>
  /// Value will be sued to create and/or identify the root structure or entry point for each target archiving storage (e.g. directory structure, database table, ...)
  /// </remarks>
  [StringLength(100, ErrorMessage = GlobalConst.ErrorMessages.MaxValueLength)]
  [Required]
  [JsonProperty(CII_PROP_SOURCE)]
  public string Source { get; set; }
  
  /// <summary>
  /// Gets or sets the hash value that was generated on the related archiving repository item.
  /// </summary>
  [Required]
  [JsonProperty(CII_PROP_CONTENTHASH)]
  public string ContentHash { get; set; }

  /// <summary>
  /// Gets or sets the (hash)list of custom/module-specific meta elements that can be used for later data queries respectively record identification.
  /// </summary>
  [Required]
  [JsonProperty(CII_PROP_METAINFOITEMS, TypeNameHandling = TypeNameHandling.None)]
  public Dictionary<string, object> MetaInfoItems { get; set; }
}