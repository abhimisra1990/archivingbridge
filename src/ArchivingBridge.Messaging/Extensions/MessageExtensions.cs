// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;

public static class MessageExtensions
{
  public static ArchivingExportRequestPayload? ExportRequestPayload(this ArchivingExportRequest obj)
  {
    return obj.PayLoad as ArchivingExportRequestPayload;
  }
}
