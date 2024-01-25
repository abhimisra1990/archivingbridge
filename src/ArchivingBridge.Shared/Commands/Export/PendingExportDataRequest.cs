// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class PendingExportDataRequest : IRequest<ICollection<ExportDataRecord>>
{
  public Guid ConfigKey { get; set; }

  public int MinAge { get; set; }
}
