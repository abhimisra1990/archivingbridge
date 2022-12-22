// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;

public static class MessageExtensions
{
  public static ArchivingExportRequestPayload? ExportRequestPayload(this ArchivingExportRequest obj)
  {
    return obj.PayLoad as ArchivingExportRequestPayload;
  }

  public static ArchivingExportAck Acknowledgement(this ArchivingExportRequest obj, string sender = MessagingConstants.DEFAULT_SENDER)
  {
    return new ArchivingExportAck
    {
      MsgSender = sender,
      ContentId = obj.ContentId,
      MsgId = obj.MsgId,
      CorrelationId = obj.CorrelationId,
      OwnerId = obj.OwnerId,
    };
  }

  public static void SetError(this ArchivingExportAck obj, int code, string? message)
  {
    obj.PayLoad = new ArchivingErrorPayload
    {
      Error = new ErrorDetail
      {
        Code = code,
        Description = message
      }
    };
  }
}
