// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Exceptions;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport
{
  public static class MessagePayloadParser
  {
    public static JToken? ExtractMetaInfoItems(this ArchivingExportRequestPayload? payload)
    {
      //Validation and parsing values
      if (payload == null) return null;

      var metaInfoItems = payload.ContentInfo.MetaInfoItems;
      return JObject.FromObject(metaInfoItems) ?? throw new MessagePayloadFormatException("Nested 'metaInfoItems' object was not found in message payload json");
    }
  }
}
