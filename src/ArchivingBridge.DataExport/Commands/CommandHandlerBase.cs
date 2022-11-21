// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class CommandHandlerBase
{
  protected readonly ILogger _logger;
  protected readonly IExportBufferRepo _exportBufferRepo;

  public CommandHandlerBase(ILogger logger, IExportBufferRepo exportBufferRepo)
  {
    _logger = logger;
    _exportBufferRepo = exportBufferRepo;
  }
}