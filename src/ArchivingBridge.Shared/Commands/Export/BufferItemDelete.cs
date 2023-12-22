// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class BufferItemDelete : IRequest<bool?>
{
  public Guid Identifier { get; set; }

}
