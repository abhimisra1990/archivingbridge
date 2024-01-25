// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class ExportBundleDelete : IRequest<bool>
{
  public Guid Identifier { get; set; }
}
