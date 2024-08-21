// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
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
    public static bool ValidateAndCompareArchiveRouteParameters(ArchivingExportRequestPayload payload,JToken? archiveRouteParamsFromDb)
    {
      JToken metaInfoItems = payload.ExtractMetaInfoItems();
      JToken? archiveRouteParameters = metaInfoItems[Constants.ARCHIVE_ROUTE_PARAMS];
      if (archiveRouteParameters == null || archiveRouteParamsFromDb == null)
      {
        //backward compatibility
        return true;
      }

      return JToken.DeepEquals(archiveRouteParameters, archiveRouteParamsFromDb);
    }
  }
}
