// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class ExportBundleCreate : IRequest<Guid>
{
  public Guid Identifier { get; set; }

  public Guid ConfigKey { get; set; }

  public ExportBundleState? State { get; set; }

  public List<Guid>? BufferItems { get; set; }

  public string? CustomData { get; set; }
}
