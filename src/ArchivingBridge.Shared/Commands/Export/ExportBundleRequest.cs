// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class ExportBundleRequest : IRequest<List<ExportDataBundle>>
{
  public ExportBundleState? State { get; set; }

  public Guid ConfigKey { get; set; }

  public int? MinAge { get; set; }
}
