// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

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
    public static bool ValidateAndCompareArchiveRouteParameters(ArchivingExportRequestPayload? payload, ArchiveRouteParameters? archiveRouteParamsFromDb)
    {
      // Extract the archive route parameters from the payload's meta info items
      var archiveRouteParametersToken = payload?.ExtractMetaInfoItems()?[Constants.ARCHIVE_ROUTE_PARAMS];

      // If either the token or the parameters from the database are null, assume compatibility for backward compatibility
      if (archiveRouteParametersToken == null || archiveRouteParamsFromDb == null)
      {
        return true;
      }

      // Deserialize the JSON token into an ArchiveRouteParameters object
      var archiveRouteParameters = archiveRouteParametersToken.ToObject<ArchiveRouteParameters>();

      // If the deserialization is successful, compare Plant and Product; otherwise, return false
      return archiveRouteParameters != null &&
             archiveRouteParameters.Plant == archiveRouteParamsFromDb.Plant &&
             archiveRouteParameters.Product == archiveRouteParamsFromDb.Product;
    }
  }
}
