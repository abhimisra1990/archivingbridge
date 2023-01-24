// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem;

public class FileSystemAdapter
{
  private readonly IMediator _mediator;
  private readonly ILogger<FileSystemAdapter> _logger;
  private readonly ILoggerFactory _loggerFactory;

  /// <summary>
  /// Initializes a new instance of the <see cref="FileSystemAdapter"/> class.
  /// </summary>
  /// <param name="logger">The logger.</param>
  /// <param name="mediator">The mediator.</param>
  /// <param name="loggerFactory">The logger factory.</param>
  public FileSystemAdapter(ILogger<FileSystemAdapter> logger, IMediator mediator, ILoggerFactory loggerFactory)
  {
    _logger = logger;
    _mediator = mediator;
    _loggerFactory = loggerFactory;
  }

}