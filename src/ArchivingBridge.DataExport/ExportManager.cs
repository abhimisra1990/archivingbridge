// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Model;
using Microsoft.Extensions.Logging;
using Exception = System.Exception;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ExportManager : IExportManager
{
  private readonly ILogger<ExportManager> _logger;
  private readonly IConfigDataRepo _configDataRepo;
  private readonly IExportMessageProvider _exportMessageProvider;
  private readonly ArchiveAdapterResolver _adapterResolver;

  private readonly Dictionary<Guid, IArchivingAdapter> _adapters = new();

  public ExportManager(ILogger<ExportManager> logger, IConfigDataRepo configDataRepo, IExportMessageProvider exportMessageProvider, ArchiveAdapterResolver adapterResolver)
  {
    _logger = logger;
    _configDataRepo = configDataRepo;
    _exportMessageProvider = exportMessageProvider;
    _adapterResolver = adapterResolver;
  }

  private void ArchivingItemProcessingRequested(object? sender, ArchivingExportItem e)
  {
    try
    {
      // get appropriate target arch object & notify for processing
      var succeeded = _adapters[e.ConfigKey].ProcessRequest(e);

      // TODO: update state required / reasonable ?

      if (succeeded)
        return;

    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    _logger.LogWarning("Failed to process new archiving message with ID {id} and related config kes {key} by configured target system adapter.", e.Identifier, e.ConfigKey);

  }

  public bool Start()
  {
    _exportMessageProvider.ItemProcessed += ArchivingItemProcessingRequested;


    return Initialize();
  }

  public void Stop()
  {
    _exportMessageProvider.ItemProcessed -= ArchivingItemProcessingRequested;
  }

  /// <inheritdoc />
  public void Dispose()
  {
    Stop();
  }

  private bool Initialize()
  {
    try
    {
      var adapters = _configDataRepo.ReadAll()
                                    .GetAwaiter()
                                    .GetResult();

      foreach (var item in adapters)
      {
        var adapter = _adapterResolver.Invoke(item.AdapterType);
        _adapters.Add(item.Identifier, adapter);
      }
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
      return false;
    }

    return true;
  }
}
