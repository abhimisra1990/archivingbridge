// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;

internal static class ModelExtensions
{
  public static ArchivingExportRequestPayload Convert(this Payload obj)
  {
    var target = System.Convert.ChangeType(obj, typeof(ArchivingExportRequestPayload));

    return (ArchivingExportRequestPayload)target;
  }


}
