// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;

public class ProductionArchiveAdapter : IArchivingAdapter
{
  private const int SleepTimeProcessing = 500;
  private const int SleepTimeReenterProcess = 60000;
  private const int MaxReenterCopyProcessCount = 3;
  private const int MinAgeHours = 48;

  private readonly IMediator _mediator;
  private readonly ILoggerFactory _loggerFactory;
  private readonly IDatasourceConfig _dsConfig;
  private readonly ILogger<ProductionArchiveAdapter> _logger;
  private Guid? _configKey;
  private readonly Queue<ExportNotification> _exportNotifications = new();
  private MetadataExtractor? _metadataExtractor;
  private bool _running;
  private readonly List<Task> _workers = new();
  private readonly List<ExportDataRecord> _records = new();
  private readonly object _bundleLockObj = new object();
  private int _reenterCopyProcessCount = 0;

  /// <summary>
  /// Initializes a new instance of the <see cref="ProductionArchiveAdapter"/> class.
  /// </summary>
  /// <param name="logger">The logger.</param>
  /// <param name="mediator">The mediator.</param>
  /// <param name="loggerFactory">The logger factory.</param>
  /// <param name="dsConfig">The ds configuration.</param>
  public ProductionArchiveAdapter(ILogger<ProductionArchiveAdapter> logger, IMediator mediator, ILoggerFactory loggerFactory, IDatasourceConfig dsConfig)
  {
    _logger = logger;
    _mediator = mediator;
    _loggerFactory = loggerFactory;
    _dsConfig = dsConfig;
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
    _configKey = config?.Identifier;

    if (_running)
    {
      _running = false;
      // TODO: Check if timeout needs to be a configurable value. 10 secs enough?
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

    _metadataExtractor = new MetadataExtractor(prodArchiveCfg, _logger, _mediator);

    _logger.LogInformation($"MetadataExtractor successfully initialized.");

    // TODO: Get Workers count from config
    int workers = 1;

    for (int i = 0; i < workers; i++)
    {
      _workers.Add(Task.Run(WorkOffQueue));
    }

    return true;
  }

  private void WorkOffQueue()
  {
    while (_running)
    {
      if (_reenterCopyProcessCount < MaxReenterCopyProcessCount)
      {
        Task.Run(() => CheckReEnterBundleCopyProcess(_configKey));
      }

      if (_exportNotifications.Count == 0)
      {
        ExportDataRecord[] records;

        lock (_records)
        {
          records = new ExportDataRecord[_records.Count];
          _records.CopyTo(records);
          _records.Clear();
        }

        Task.Run(() => ProcessRecords(records));
        Thread.Sleep(SleepTimeProcessing);
        continue;
      }

      ExportNotification item;
      lock (_exportNotifications)
      {
        item = _exportNotifications.Dequeue();
      }

      CollectItem(item);
    }

    _logger.LogInformation("Archiving queue processing stopped!");
  }

  private async void CollectItem(ExportNotification? item)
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

  private void ProcessRecords(IEnumerable<ExportDataRecord> records)
  {
    var exportRecords = records as ExportDataRecord[] ?? records.ToArray();
    if (!exportRecords.Any()) return;

    try
    {
      _metadataExtractor?.ProcessRecordItems(exportRecords);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
      throw;
    }
  }

  /// <summary>
  /// Checks to re-enter bundle copy process, if not copied bundle entries are found.
  /// </summary>
  /// <param name="configKey">The configuration key.</param>
  private async void CheckReEnterBundleCopyProcess(Guid? configKey)
  {
    ExportBundleRequest exportBundleRequest;

    lock (_bundleLockObj)
    {
      _reenterCopyProcessCount++;
    }

    LogFlatDirectory("/");
    LogDirectoryStructure("/mnt");
    LogDirectoryStructure("/media");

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

    if (exportDataBundles is { Count: > 0 })
    {
      lock (_bundleLockObj)
      {
        _metadataExtractor?.ReEnterBundleCopyProcess(exportDataBundles);
      }
    }
    else
    {
      Thread.Sleep(SleepTimeReenterProcess);
    }

    lock (_bundleLockObj)
    {
      _reenterCopyProcessCount--;
    }
  }

  private void LogFlatDirectory(string rootDirectory)
  {
    _logger.LogInformation($"Started to log directory entries for \"{rootDirectory}\".");

    try
    {
      var directories = Directory.GetDirectories(rootDirectory);

      foreach (var subDirectory in directories)
        _logger.LogInformation($"FLAT DIR: \"{subDirectory}\"");

      _logger.LogInformation($"Finished to log directory entries for \"{rootDirectory}\".");
    }
    catch (Exception exc)
    {
      _logger.LogInformation($"Error accessing directory: \"{rootDirectory}\": {exc}");
    }
  }

  private void LogDirectoryStructure(string rootDirectory)
  {
    _logger.LogInformation($"Started to log directory structure for \"{rootDirectory}\".");

    try
    {
      var directories = Directory.GetDirectories(rootDirectory);

      foreach (var subDirectory in directories)
        LogSubDirectories(subDirectory);

      _logger.LogInformation($"Finished to log directory structure for \"{rootDirectory}\".");
    }
    catch (Exception exc)
    {
      _logger.LogInformation($"Error accessing directory: \"{rootDirectory}\": {exc}");
    }
  }

  private void LogSubDirectories(string directory)
  {
    try
    {
      _logger.LogInformation($"DIR: \"{directory}\"");
      var directories = Directory.GetDirectories(directory);
      foreach (var subDirectory in directories)
      {
        LogSubDirectories(subDirectory);
      }
    }
    catch (Exception exc)
    {
      _logger.LogInformation($"Error accessing directory: \"{directory}\": {exc}");
    }
  }
}