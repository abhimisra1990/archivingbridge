// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

namespace ArchivingBridge.Service.Core;

public class ExportService : BackgroundService
{
  private readonly ILogger<ExportService> _logger;
  private readonly IExportManager _exportManager;

  /// <inheritdoc />
  public ExportService(ILogger<ExportService> logger, IExportManager exportManager)
  {
    _logger = logger;
    _exportManager = exportManager;
  }

  /// <inheritdoc />
  protected override Task ExecuteAsync(CancellationToken stoppingToken)
  {
    throw new NotImplementedException();
  }
}
