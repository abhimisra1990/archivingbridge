// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Exceptions;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport
{
  /// <summary>
  /// Extract nested items from payload
  /// </summary>
  public static class MessagePayloadParser
  {
    /// <summary>
    /// extract source nested json item
    /// </summary>
    /// <param name="payload"></param>
    /// <returns></returns>
    /// <exception cref="MessagePayloadFormatException"></exception>
    public static JToken? ExtractSourceInfo(this ArchivingExportRequestPayload? payload)
    {
      var source = payload?.ContentInfo?.Source;
      //Validation and parsing values
      if (string.IsNullOrWhiteSpace(source)) return null;

      try
      {
        return JToken.Parse(source);
      }
      catch (Exception)
      {
        throw new MessagePayloadFormatException("Nested 'source' is invalid json in message payload json");
      }
      
    }
  }
}
