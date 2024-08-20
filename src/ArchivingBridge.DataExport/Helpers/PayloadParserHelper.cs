using Bosch.Foundation.Messaging.Shared.Model;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Helpers
{
  public static class PayloadParserHelper
  {
    /// <summary>
    /// Validate & Compare Archive Route Parameters
    /// </summary>
    /// <param name="payload"></param>
    /// <param name="archiveRouteParamsFromDb"></param>
    /// <returns>true/false</returns>
    public static bool ValidateAndCompareArchiveRouteParameters(ExtendedEntityEventPayload payload,string archiveRouteParamsFromDb)
    {
      JToken telegramHeader = payload.ExtractTelegramHeader();
      JToken? archiveRouteParameters = telegramHeader[Constants.ARCHIVE_ROUTE_PARAMS];
      if (archiveRouteParameters == null)
      {
        //backward compatibility
        return true;
      }

      return string.Equals(archiveRouteParameters.ToString(), archiveRouteParamsFromDb);
    }
  }
}
