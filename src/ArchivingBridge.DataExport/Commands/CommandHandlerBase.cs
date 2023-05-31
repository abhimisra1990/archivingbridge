// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

/// <summary>
/// Base class for <see cref="IRequestHandler{TRequest,TResponse}"/> implementations.
/// </summary>
public class CommandHandlerBase
{
  protected readonly ILogger _logger;
  protected readonly IExportBufferRepo _exportBufferRepo;
  protected readonly IServiceScopeFactory _serviceScopeFactory;

  private CommandHandlerBase(ILogger logger)
  {
    _logger = logger;
  }

  public CommandHandlerBase(ILogger logger, IServiceScopeFactory serviceScopeFactory) : this(logger)
  {
    _logger = logger;
    _serviceScopeFactory = serviceScopeFactory;
    _exportBufferRepo = null!;

  }

  public CommandHandlerBase(ILogger logger, IExportBufferRepo exportBufferRepo) : this (logger)
  {
    _exportBufferRepo = exportBufferRepo;
  }
}