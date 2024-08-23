// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Helpers
{
  public static class PayloadParserHelper
  {
    /// <summary>
    /// Validate & Compare Archive Route Parameters
    /// Handled Backward Compatibility
    /// </summary>
    /// <param name="payload"></param>
    /// <param name="archiveRouteParamsFromDb"></param>
    /// <returns>true/false</returns>
    public static bool ValidateAndCompareArchiveRouteParameters(ArchivingExportRequestPayload? payload, JToken? archiveRouteParamsFromDb)
    {
      // Extract the archive route parameters from the payload's meta info items
      var archiveRouteParametersToken = payload?.ExtractMetaInfoItems()?[Constants.ARCHIVE_ROUTE_PARAMS];

      // If either the token or the parameters from the database are null, assume compatibility for backward compatibility
      if (archiveRouteParametersToken == null)
      {
        return true;
      }

      return JToken.DeepEquals(archiveRouteParametersToken, archiveRouteParamsFromDb);
    }
  }
}
