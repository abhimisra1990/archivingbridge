// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using ArchivingBridge.Contracts.Model.Messaging;

namespace ArchivingBridge.Messaging.Extension;

public static class MessageExtensions
{
  public static ArchivingExportRequestPayload? ExportRequestPayload(this ArchivingExportRequest obj)
  {
    return obj.PayLoad as ArchivingExportRequestPayload;
  }
}
