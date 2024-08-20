using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Exceptions;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport
{
  public static class MessagePayloadParser
  {
    internal static class MessageIdentifiers
    {
      public const string ArchiveRouteParameters = "archiveRouteParameters";
      public const string Plant = "plant";
      public const string Product = "product";
    }
    public static JToken ExtractMetaInfoItems(this ArchivingExportRequestPayload payload)
    {
      //Validation and parsing values
      var metaInfoItems = payload.ContentInfo.MetaInfoItems;
      //what to validate ?
      //if (checkContentType)
      //{
      //  var contentType = documentRoot[MessageIdentifiers.ContentType].ToString() ?? throw new MessagePayloadFormatException("'contentType' attribute was not found in message payload json");
      //  if (contentType != "QualityData")
      //  {
      //    throw new MessagePayloadFormatException("'contentType' attribute has value other than 'QualityData'");
      //  }
      //}

      return JObject.FromObject(metaInfoItems) ?? throw new MessagePayloadFormatException("Nested 'metaInfoItems' object was not found in message payload json");
    }
  }
}
