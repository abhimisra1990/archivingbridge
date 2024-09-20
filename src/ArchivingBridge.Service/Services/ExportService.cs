// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

namespace Bosch.Nexeed.ArchivingBridge.Services;

public class ExportService : BackgroundService
{
  private readonly IExportManager _exportManager;
  private readonly ILogger<ExportService> _logger;
  private bool _started;

  public ExportService(IExportManager exportManager, ILogger<ExportService> logger)
  {
    _exportManager = exportManager;
    _logger = logger;
  }

  /// <inheritdoc />
  protected override Task ExecuteAsync(CancellationToken stoppingToken)
  {
    Console.WriteLine("Starting archiving export service.");
    _logger.LogInformation("Starting archiving export service.");
    if (!_exportManager.Start())
    {
      _logger.LogError("Failed to start archiving export service! Check application log for detailed information.");
      throw new InvalidOperationException("Failed to start archiving export service! Check application log for detailed information.");
    }
    _started = true;
    _logger.LogInformation("Archiving export service started successfully.");

    return Task.CompletedTask;
  }

  /// <inheritdoc />
  public override Task StopAsync(CancellationToken cancellationToken)
  {
    if (_started)
    {
      _logger.LogInformation("Stopping archiving export service.");
      _exportManager.Stop();
      _logger.LogInformation("Archiving export service stopped successfully.");
    }

    return base.StopAsync(cancellationToken);
  }
}

