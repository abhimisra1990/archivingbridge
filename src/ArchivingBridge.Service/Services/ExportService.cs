// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

namespace Bosch.Nexeed.ArchivingBridge.Services;

public class ExportService : BackgroundService
{
  private readonly ILogger<ExportService> _logger;
  private readonly IExportManager _exportManager;
  private bool _started;

  public ExportService(ILogger<ExportService> logger, IExportManager exportManager)
  {
    _logger = logger;
    _exportManager = exportManager;
  }

  /// <inheritdoc />
  protected override Task ExecuteAsync(CancellationToken stoppingToken)
  {
    if (!_exportManager.Start())
    {
      throw new Exception("Failed to start archiving export service! Check application log for detailed information.");
    }
    _started = true;

    return Task.CompletedTask;
  }


  /// <inheritdoc />
  public override Task StopAsync(CancellationToken cancellationToken)
  {
    if (_started)
      _exportManager.Stop();

    return base.StopAsync(cancellationToken);
  }
}
