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
    /// </summary>
    /// <param name="payload"></param>
    /// <param name="archiveRouteParamsFromDb"></param>
    /// <returns>true/false</returns>
    public static bool ValidateAndCompareArchiveRouteParameters(ArchivingExportRequestPayload? payload, JToken? archiveRouteParamsFromDb)
    {
      // Extract the archive route parameters from the payload's source
      var archiveRouteParametersToken = payload?.ExtractSourceInfo();
      return CaseInsensitiveEquals(archiveRouteParametersToken, archiveRouteParamsFromDb);
    }

    private static bool CaseInsensitiveEquals(JToken? token1, JToken? token2)
    {
      // Convert both tokens to lowercase strings and compare
      var token1String = token1?.ToString().Trim();
      var token2String = token2?.ToString().Trim();

      return string.Equals(token1String, token2String, StringComparison.InvariantCultureIgnoreCase);
    }
  }
}
