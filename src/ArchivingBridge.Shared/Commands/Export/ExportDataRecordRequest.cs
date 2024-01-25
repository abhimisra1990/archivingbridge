// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class ExportDataRecordRequest : IRequest<ExportDataRecord>
{
  public Guid RecordIdentifier { get; set; }

  public string? InstanceId { get; set; }
}
