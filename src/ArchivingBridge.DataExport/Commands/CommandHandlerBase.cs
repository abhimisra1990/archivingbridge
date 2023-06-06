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
  protected readonly IServiceScopeFactory _serviceScopeFactory = null!;

  /// <summary>
  /// Creates a new instance of type <see cref="CommandHandlerBase"/>.
  /// </summary>
  /// <param name="logger">The current logger instance.</param>
  protected CommandHandlerBase(ILogger logger)
  {
    _logger = logger;
  }

  /// <summary>
  /// Creates a new instance of type <see cref="CommandHandlerBase"/>.
  /// </summary>
  /// <param name="logger">The logger instance.</param>
  /// <param name="serviceScopeFactory">Factory instance providing service-scope access.</param>
  public CommandHandlerBase(ILogger logger, IServiceScopeFactory serviceScopeFactory) : this(logger)
  {
    _logger = logger;
    _serviceScopeFactory = serviceScopeFactory;
  }
  
}