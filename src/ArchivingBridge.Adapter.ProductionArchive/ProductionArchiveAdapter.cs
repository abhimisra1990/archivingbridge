// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Collections.Concurrent;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;

/// <summary>
/// Represents an adapter for archiving production data.
/// </summary>
public class ProductionArchiveAdapter : IArchivingAdapter
{
  /// <summary>
  /// The sleep time for processing in milliseconds.
  /// </summary>
  private const int SleepTimeProcessing = 500;

  /// <summary>
  /// The sleep time for reentering the bundle copy process in milliseconds.
  /// </summary>
  private const int SleepTimeReenterProcess = 60000;

  /// <summary>
  /// The maximum number of times to reenter the bundle copy process.
  /// </summary>
  private const int MaxReenterCopyProcessCount = 3;

  /// <summary>
  /// The minimum age of the data in hours.
  /// </summary>
  private const int MinAgeHours = 48;

  private readonly IMediator _mediator;
  private readonly ILogger<ProductionArchiveAdapter> _logger;
  private Guid? _configKey;
  private readonly ConcurrentQueue<ExportNotification> _exportNotifications = new ConcurrentQueue<ExportNotification>();
  private MetadataExtractor? _metadataExtractor;
  private bool _running;
  private readonly List<Task> _workers = new List<Task>();
  private readonly List<ExportDataRecord> _records = new List<ExportDataRecord>();
  private readonly object _bundleLockObj = new object();
  private int _reenterCopyProcessCount = 0;
  private readonly IDelayProvider _delayProvider;

  /// <summary>
  /// Initializes a new instance of the <see cref="ProductionArchiveAdapter"/> class.
  /// </summary>
  /// <param name="logger">The logger.</param>
  /// <param name="mediator">The mediator.</param>
  /// <param name="delayProvider">The delay provider.</param>
  public ProductionArchiveAdapter(ILogger<ProductionArchiveAdapter> logger, IMediator mediator, IDelayProvider delayProvider)
  {
    _logger = logger;
    _mediator = mediator;
    _delayProvider = delayProvider;
  }

  /// <summary>
  /// Processes the export notification.
  /// </summary>
  /// <param name="exportNotification">The export notification.</param>
  /// <returns>True if the request was processed successfully; otherwise, false.</returns>
  public bool ProcessRequest(ExportNotification exportNotification)
  {
    _exportNotifications.Enqueue(exportNotification);
    return true;
  }

  /// <summary>
  /// Initializes the adapter with the specified configuration.
  /// </summary>
  /// <param name="config">The module configuration.</param>
  /// <returns>True if the initialization was successful; otherwise, false.</returns>
  public bool Initialize(ModuleConfig? config)
  {
    _configKey = config?.Identifier;

    if (_running)
    {
      _running = false;
      Task.WaitAll(_workers.ToArray(), TimeSpan.FromSeconds(10));
      _workers.Clear();
    }

    var prodArchiveCfg = config?.GetConfig<ProdArchiveConfig>("adapter");

    if (prodArchiveCfg == null)
    {
      const string message = "A corresponding module configuration was not provided.";
      _logger.LogError(message);
      throw new ArgumentException(message, nameof(config));
    }

    _running = true;

    _metadataExtractor = new MetadataExtractor(prodArchiveCfg, _logger, _mediator, _delayProvider);

    _logger.LogInformation($"MetadataExtractor successfully initialized.");

    int workers = 1; // TODO: Get Workers count from config

    for (int i = 0; i < workers; i++)
    {
      _workers.Add(Task.Run(WorkOffQueue));
    }

    return true;
  }

  /// <summary>
  /// Works off the export notification queue.
  /// </summary>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task WorkOffQueue()
  {
    while (_running)
    {
      if (_reenterCopyProcessCount < MaxReenterCopyProcessCount)
      {
        await CheckReEnterBundleCopyProcess(_configKey);
      }

      if (_exportNotifications.IsEmpty)
      {
        ExportDataRecord[] records;

        lock (_records)
        {
          records = _records.ToArray();
          _records.Clear();
        }

        await ProcessRecords(records);
        await _delayProvider.SleepAsync(SleepTimeProcessing);
        continue;
      }

      if (_exportNotifications.TryDequeue(out var item))
      {
        await CollectItem(item);
      }
    }

    _logger.LogInformation("Archiving queue processing stopped!");
  }

  /// <summary>
  /// Collects the export item.
  /// </summary>
  /// <param name="item">The export notification item.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task CollectItem(ExportNotification? item)
  {
    if (item == null) return;

    try
    {
      var record = await _mediator.Send(new ExportDataRecordRequest
      {
        RecordIdentifier = item.Identifier,
        InstanceId = "Default" // Add current POD name/Identifier here
      });

      if (record == null)
      {
        _logger.LogWarning("Failed to read essential repo data for record identifier {id}", item.Identifier);
        return;
      }

      lock (_records)
      {
        _records.Add(record);
      }
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
      throw;
    }
  }

  /// <summary>
  /// Processes the export records.
  /// </summary>
  /// <param name="records">The export records.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task ProcessRecords(IEnumerable<ExportDataRecord> records)
  {
    var exportRecords = records.ToArray();
    if (!exportRecords.Any()) return;

    try
    {
      _logger.LogInformation($"{exportRecords.Length} items to be archived into production archive in this chunk.");

      if (_metadataExtractor != null)
      {
        await _metadataExtractor.ProcessRecordItems(exportRecords);
      }
      else
      {
        // Handle the case when _metadataExtractor is null
        _logger.LogError("MetadataExtractor is null. Unable to process record items.");
        // You can throw an exception or handle the error in a different way based on your requirements.
      }
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
      throw;
    }
  }

  /// <summary>
  /// Checks and reenters the bundle copy process.
  /// </summary>
  /// <param name="configKey">The configuration key.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task CheckReEnterBundleCopyProcess(Guid? configKey)
  {
    ExportBundleRequest exportBundleRequest;

    lock (_bundleLockObj)
    {
      _reenterCopyProcessCount++;
    }

    if (configKey != null)
    {
      exportBundleRequest = new ExportBundleRequest
      {
        ConfigKey = configKey.Value,
        MinAge = MinAgeHours
      };
    }
    else
    {
      exportBundleRequest = new ExportBundleRequest
      {
        MinAge = MinAgeHours
      };
    }

    var exportDataBundles = await _mediator.Send(exportBundleRequest);

    if (exportDataBundles?.Count > 0)
    {
      lock (_bundleLockObj)
      {
        _metadataExtractor?.ReEnterBundleCopyProcess(exportDataBundles);
      }
    }
    else
    {
      await _delayProvider.SleepAsync(SleepTimeReenterProcess);
    }

    lock (_bundleLockObj)
    {
      _reenterCopyProcessCount--;
    }
  }

  /// <summary>
  /// Processes the export notification asynchronously.
  /// </summary>
  /// <param name="exportNotification">The export notification.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  public async Task<bool> ProcessRequestAsync(ExportNotification exportNotification)
  {
    _exportNotifications.Enqueue(exportNotification);
    return await Task.FromResult(true);
  }

  /// <summary>
  /// Initializes the adapter asynchronously with the specified configuration.
  /// </summary>
  /// <param name="config">The module configuration.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  public async Task<bool> InitializeAsync(ModuleConfig? config)
  {
    _configKey = config?.Identifier;

    if (_running)
    {
      _running = false;
      await Task.WhenAll(_workers);
      _workers.Clear();
    }

    var prodArchiveCfg = config?.GetConfig<ProdArchiveConfig>("adapter");

    if (prodArchiveCfg == null)
    {
      const string message = "A corresponding module configuration was not provided.";
      _logger.LogError(message);
      throw new ArgumentException(message, nameof(config));
    }

    _running = true;

    _metadataExtractor = new MetadataExtractor(prodArchiveCfg, _logger, _mediator, _delayProvider);

    _logger.LogInformation($"MetadataExtractor successfully initialized.");

    int workers = 1; // TODO: Get Workers count from config

    for (int i = 0; i < workers; i++)
    {
      _workers.Add(Task.Run(WorkOffQueueAsync));
    }

    return await Task.FromResult(true);
  }

  /// <summary>
  /// Works off the export notification queue asynchronously.
  /// </summary>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task WorkOffQueueAsync()
  {
    while (_running)
    {
      if (_reenterCopyProcessCount < MaxReenterCopyProcessCount)
      {
        await CheckReEnterBundleCopyProcessAsync(_configKey);
      }

      if (_exportNotifications.IsEmpty)
      {
        ExportDataRecord[] records;

        lock (_records)
        {
          records = _records.ToArray();
          _records.Clear();
        }

        await ProcessRecordsAsync(records);
        await _delayProvider.SleepAsync(SleepTimeProcessing);
        continue;
      }

      if (_exportNotifications.TryDequeue(out var item))
      {
        await CollectItemAsync(item);
      }
    }

    _logger.LogInformation("Archiving queue processing stopped!");
  }

  private void ProcessRecord(ExportDataRecord? record, ExportNotification item)
  {
    if (record == null)
    {
      _logger.LogWarning("Failed to read essential repo data for record identifier {id}", item.Identifier);
      return;
    }

    lock (_records)
    {
      _records.Add(record);
    }
  }

  /// <summary>
  /// Collects the export item asynchronously.
  /// </summary>
  /// <param name="item">The export notification item.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task CollectItemAsync(ExportNotification? item)
  {
    if (item == null) return;

    try
    {
      var record = await _mediator.Send(new ExportDataRecordRequest
      {
        RecordIdentifier = item.Identifier,
        InstanceId = "Default" // Add current POD name/Identifier here
      });

      ProcessRecord(record, item); // Call the extracted method
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
      throw;
    }
  }

  /// <summary>
  /// Processes the export records asynchronously.
  /// </summary>
  /// <param name="records">The export records.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task ProcessRecordsAsync(IEnumerable<ExportDataRecord> records)
  {
    var exportRecords = records.ToArray();
    try
    {
      await ProcessRecordsInternalAsync(exportRecords);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
      throw;
    }
  }

  // Extracted logic for logging and processing records
  private async Task ProcessRecordsInternalAsync(ExportDataRecord[] exportRecords)
  {
    if (exportRecords.Length == 0) return;

    _logger.LogInformation($"{exportRecords.Length} items to be archived into production archive in this chunk.");
    if (_metadataExtractor != null)
    {
      await _metadataExtractor.ProcessRecordItems(exportRecords);
    }
    else
    {
      // Handle the case when _metadataExtractor is null
      _logger.LogError("MetadataExtractor is null. Unable to process record items.");
      // You can throw an exception or handle the error in a different way based on your requirements.
    }
  }

  /// <summary>
  /// Checks and reenters the bundle copy process asynchronously.
  /// </summary>
  /// <param name="configKey">The configuration key.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  private async Task CheckReEnterBundleCopyProcessAsync(Guid? configKey)
  {
    ExportBundleRequest exportBundleRequest;

    lock (_bundleLockObj)
    {
      _reenterCopyProcessCount++;
    }

    if (configKey != null)
    {
      exportBundleRequest = new ExportBundleRequest
      {
        ConfigKey = configKey.Value,
        MinAge = MinAgeHours
      };
    }
    else
    {
      exportBundleRequest = new ExportBundleRequest
      {
        MinAge = MinAgeHours
      };
    }

    var exportDataBundles = await _mediator.Send(exportBundleRequest);

    await ProcessExportDataBundlesAsync(exportDataBundles);

    lock (_bundleLockObj)
    {
      _reenterCopyProcessCount--;
    }
  }

  private async Task ProcessExportDataBundlesAsync(List<ExportDataBundle> exportDataBundles)
  {
    if (exportDataBundles?.Any() == true)
    {
      lock (_bundleLockObj)
      {
        _metadataExtractor?.ReEnterBundleCopyProcess(exportDataBundles);
      }
    }
    else
    {
      await _delayProvider.SleepAsync(SleepTimeReenterProcess);
    }
  }
}
