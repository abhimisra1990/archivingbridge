// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Commands.Export;

public class BufferItemStateUpdate : IRequest<bool>
{
  public Guid Identifier { get; set; }

  public string? Message { get; set; }

  /// <summary>
  /// Gets or sets the current archiving state of the buffer item.
  /// </summary>
  public ExportState ArchivingState { get; set; }

  public string? CustomData { get; set; }

  public Guid BundleId { get; set; }
}
