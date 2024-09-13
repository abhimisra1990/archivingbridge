// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Commands;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem;

public class FileSystemAdapter : IArchivingAdapter
{
  private const int SleepTimeProcessing = 500;
  private const int SleepTimeReenterProcess = 60000;
  private const int MaxReenterCopyProcessCount = 1;
  private const int MinAgeHours = 48;

  private readonly IMediator _mediator;
  private readonly ILogger<FileSystemAdapter> _logger;

  private Guid? _configKey;
  private readonly Queue<ExportNotification> _exportNotifications = new();
  private FileSystemExportHandler? _fileSystemExportHandler;
  private bool _running;
  private readonly List<Task> _workers = new();
  private readonly List<ExportDataRecord> _records = new();
  private readonly object _reEnterProcLockObj = new object();
  private int _reenterCopyProcessCount = 0;
  private readonly IDelayProvider _delayProvider;


  /// <summary>
  /// Initializes a new instance of the <see cref="FileSystemAdapter"/> class.
  /// </summary>
  /// <param name="logger">The logger.</param>
  /// <param name="mediator">The mediator.</param>
  /// <param name="loggerFactory">The logger factory.</param>
  public FileSystemAdapter(ILogger<FileSystemAdapter> logger, IMediator mediator, IDelayProvider delayProvider)
  {
    _logger = logger;
    _mediator = mediator;
    _delayProvider = delayProvider;

  }

  /// <inheritdoc />
  public async Task<bool> ProcessRequest(ExportNotification exportNotification)
  {
    _exportNotifications.Enqueue(exportNotification);
    _logger.LogInformation("Export notification enqueued.");
    return await Task.FromResult(true);
  }

  /// <inheritdoc />
  public async Task<bool> Initialize(ModuleConfig? config)
  {
    _configKey = config?.Identifier;

    if (_running)
    {
      _running = false;
      // TODO: Check if timeout needs to be a configurable value. 10 secs enough?
      Task.WaitAll(_workers.ToArray(), TimeSpan.FromSeconds(10));
      _workers.Clear();
    }

    var fileSystemCfg = config?.GetConfig<FileSystemConfig>("adapter");

    if (fileSystemCfg == null)
    {
      const string message = "A corresponding module configuration was not provided.";
      _logger.LogError(message);
      throw new ArgumentException(message, nameof(config));
    }

    _running = true;

    _fileSystemExportHandler = new FileSystemExportHandler(fileSystemCfg, _logger, _mediator);

    _logger.LogInformation("FileSystemExportHandler successfully initialized.");

    // TODO: Get Workers count from config
    int workers = 1;

    for (int i = 0; i < workers; i++)
    {
      _workers.Add(WorkOffQueue());
    }

    return await Task.FromResult(true);
  }

  /// <summary>
  /// Works the off queue.
  /// </summary>
  private async Task WorkOffQueue()
  {
    while (_running)
    {
     try
     {
       if (_reenterCopyProcessCount < MaxReenterCopyProcessCount)
       {
        await CheckReEnterZipFileCopyProcess(_configKey);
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

        await ProcessRecords(records);
        Thread.Sleep(SleepTimeProcessing);
        continue;
      }

        ExportNotification item;
        lock (_exportNotifications)
        {
          item = _exportNotifications.Dequeue();
        }

       CollectItem(item).GetAwaiter().GetResult();
      }
      catch(Exception ex)
      {
       _logger.LogError(ex, "Error occurred while processing the queue.");
      }
     }

    _logger.LogInformation("Archiving queue processing stopped!");
  }

  /// <summary>
  /// Collects the export notification item.
  /// </summary>
  /// <param name="item">The export notification item.</param>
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

      _logger.LogInformation("Record collected for identifier {id}", item.Identifier);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error occurred while collecting the item.");
      throw;
    }
  }

  /// <summary>
  /// Processes the export data records.
  /// </summary>
  /// <param name="records">The export data records.</param>
  private async Task ProcessRecords(IEnumerable<ExportDataRecord> records)
  {
    var exportRecords = records as ExportDataRecord[] ?? records.ToArray();
    if (!exportRecords.Any()) return;

    try
    {
      Console.WriteLine($"{exportRecords.Length} items to be archived into filesystem in this chunk.");
      _logger.LogInformation("{count} items to be archived into filesystem in this chunk.", exportRecords.Length);
      _fileSystemExportHandler?.ArchiveZipFiles(exportRecords);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error occurred while processing records.");
      throw;
    }
  }


  /// <summary>
  /// Checks to re-enter zip file copy process, if export buffer entries are found, that are older than 24 hours.
  /// </summary>
  /// <param name="configKey">The configuration key.</param>
  private async Task CheckReEnterZipFileCopyProcess(Guid? configKey)
  {
    PendingExportDataRequest pendingExportDataRequest;

    lock (_reEnterProcLockObj)
    {
      _reenterCopyProcessCount++;
    }

    if (configKey != null)
    {
      pendingExportDataRequest = new PendingExportDataRequest
      {
        ConfigKey = configKey.Value,
        MinAge = MinAgeHours
      };
    }
    else
    {
      pendingExportDataRequest = new PendingExportDataRequest
      {
        MinAge = MinAgeHours
      };
    }

    var exportDataBundles = await _mediator.Send(pendingExportDataRequest);

    if (exportDataBundles is { Count: > 0 })
    {
      lock (_reEnterProcLockObj)
      {
        SetExportDataItemsToPending(exportDataBundles);

        _fileSystemExportHandler?.ReEnterZipFilesCopyProcess(exportDataBundles);
      }
    }
    else
    {
      _logger.LogWarning("No export data bundles found for re-entering zip file copy process.");
      Thread.Sleep(SleepTimeReenterProcess);
    }

    lock (_reEnterProcLockObj)
    {
      _reenterCopyProcessCount--;
    }
  }

  /// <summary>
  /// Sets the export data items to pending.
  /// </summary>
  /// <param name="exportDataItems">The export data items.</param>
  private void SetExportDataItemsToPending(ICollection<ExportDataRecord> exportDataItems)
  {
    foreach (var curExportDataItem in exportDataItems)
    {
      var sendRes = _mediator.Send(new BufferItemStateUpdate
      {
        Identifier = curExportDataItem.Identifier,
        ArchivingState = ExportState.Pending,
      }).GetAwaiter().GetResult();

      if (!sendRes)
      {
        _logger.LogError("Could not update export buffer item in database for identifier {id}!", curExportDataItem.Identifier);
      }
    }
    _logger.LogInformation("Export buffer item set to pending ");
  }
}
