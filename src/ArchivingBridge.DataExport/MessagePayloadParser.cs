using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.DataExport.Exceptions;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport
{
  public static class MessagePayloadParser
  {
    internal static class MessageIdentifiers
    {
      public const string Documents = "documents";
      public const string BasicInfo = "basicInfo";
      public const string Document = "document";
      public const string Command = "command";
      public const string ContentType = "contentType";
      public const string Group = "group";
      public const string GroupFlag = "groupFlag";
      public const string Id = "id";
      public const string Identifier = "identifier";
      public const string Package = "package";
      public const string Packages = "packages";
      public const string Packaging = "packaging";
      public const string PartDetails = "partDetails";
      public const string Result = "result";
      public const string ResultDate = "resultDate";
      public const string Results = "results";
      public const string State = "state";
      public const string Type = "type";
      public const string ArchiveRouteParameters = "archiveRouteParameters";
      public const string Plant = "plant";
      public const string Product = "product";

    }
    public static JToken ExtractTelegramHeader(this ExtendedEntityEventPayload payload)
    {
      var document = GetDocument(payload);
      var telegramHeader = document.SelectToken(MessageIdentifiers.BasicInfo) ?? throw new MessagePayloadFormatException("'basicInfo' object was not found in message json");

      return telegramHeader;
    }

    private static JToken GetDocument(ExtendedEntityEventPayload payload, bool checkContentType = true)
    {
      //Validation and parsing values
      var documentRoot = payload.Document;
      if (checkContentType)
      {
        var contentType = documentRoot.Value<string>(MessageIdentifiers.ContentType) ?? throw new MessagePayloadFormatException("'contentType' attribute was not found in message payload json");
        if (contentType != "QualityData")
        {
          throw new MessagePayloadFormatException("'contentType' attribute has value other than 'QualityData'");
        }
      }

      return documentRoot.SelectToken(MessageIdentifiers.Document) ?? throw new MessagePayloadFormatException("Nested 'document' object was not found in message payload json");
    }
  }
}
