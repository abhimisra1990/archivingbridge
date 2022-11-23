// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using ArchivingBridge.Adapter.ZipFileHandler;
using Microsoft.Extensions.DependencyInjection;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;

public class ProductionArchiveAdapter : IArchivingAdapter
{
  private readonly IMediator _mediator;
  private readonly ILogger<ProductionArchiveAdapter> _logger;
  private readonly Queue<ExportNotification> _exportNotifications = new();
  private MetadataExtractor _metadataExtractor;
  private bool _running;

  public ProductionArchiveAdapter(ILogger<ProductionArchiveAdapter> logger, IMediator mediator)
  {
    _logger = logger;
    _mediator = mediator;

  }

  /// <inheritdoc />
  public bool ProcessRequest(ExportNotification exportNotification)
  {
    lock (_exportNotifications)
    {
      _exportNotifications.Enqueue(exportNotification);
    }

    return true;
  }

  
  /// <inheritdoc />
  public bool Initialize(ModuleConfig? config)
  {
    if (config == null)
    {
      throw new ArgumentNullException(nameof(config));
    }

    _running = true;

    _metadataExtractor = new MetadataExtractor(JsonDocument.Parse("{\r\n  \"config\": 1000}") /* config.Settings.FirstOrDefault().Value */);

    _logger.LogInformation($"MetadataExtractor successfully initialized.");

    // TODO: Get Workers count from config
    int workers = 1;

    for (int i = 0; i < workers; i++)
    {
      Task.Run(WorkfOffQueue);
    }

    return true;
  }

  private void WorkfOffQueue()
  {
    while (_running)
    {
      if (_exportNotifications.Count == 0)
      {
        Thread.Sleep(500);
        continue;
      }

      ExportNotification item;
      lock (_exportNotifications)
      {
        item = _exportNotifications.Dequeue();
      }
      
      ProcessItem(item);
    }

    _logger.LogInformation("Archiving queue processing stopped!");
  }

  private async void ProcessItem(ExportNotification? item)
  {
    if (item == null) return;

    try
    {
      var record = await _mediator.Send(new ExportDataRecordRequest()
      {
        RecordIdentifier = item.Identifier,
        InstanceId = "Default" // Add current POD name/Identifier here
      });


      if (record == null)
      {
        _logger.LogWarning("Failed to read essential repo data for record identifier {id}", item.Identifier);
        return;
      }

      _metadataExtractor.Extract(new [] { record });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
      throw;
    }
  }
}