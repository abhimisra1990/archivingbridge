// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem;

public class FileSystemAdapter
{
  private readonly IMediator _mediator;
  private readonly ILogger<FileSystemAdapter> _logger;

  public FileSystemAdapter(ILogger<FileSystemAdapter> logger, IMediator mediator)
  {
    _logger = logger;
    _mediator = mediator;

  }
}