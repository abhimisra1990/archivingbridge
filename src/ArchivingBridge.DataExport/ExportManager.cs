// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Microsoft.Extensions.Logging;
using Exception = System.Exception;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ExportManager : IExportManager
{
  private readonly ILogger<ExportManager> _logger;
  private readonly IConfigDataRepo _configDataRepo;
  private readonly IExportMessageProvider _exportMessageProvider;
  private readonly ArchivingAdapterResolver _adapterResolver;

  private readonly Dictionary<Guid, IArchivingAdapter> _adapters = new();

  public ExportManager(ILogger<ExportManager> logger, IConfigDataRepo configDataRepo, IExportMessageProvider exportMessageProvider, ArchivingAdapterResolver adapterResolver)
  {
    _logger = logger;
    _configDataRepo = configDataRepo;
    _exportMessageProvider = exportMessageProvider;
    _adapterResolver = adapterResolver;
  }

  private void ArchivingItemProcessingRequested(object? sender, ExportNotification e)
  {
    Process(e);
  }

  public void Process(ExportNotification exportNotification)
  {
    try
    {
      Task.Run(() =>
               {
                 try
                 {
                   // get appropriate target arch object & notify for processing
                   var succeeded = _adapters[exportNotification.ConfigKey].ProcessRequest(exportNotification);
                   if (succeeded)
                   {
                     _logger.LogDebug("Successfully triggered new archiving request for id {id} and config {config}", exportNotification.Identifier, exportNotification.ConfigKey);
                     return;
                   }

                   // TODO: update state required / reasonable ?
                 }
                 catch (Exception ex)
                 {
                   _logger.LogError(ex, null);
                 }
                 _logger.LogWarning("Failed to process new archiving message with ID {id} and related config key {key} by configured target system adapter.", exportNotification.Identifier, exportNotification.ConfigKey);
               });


    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }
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

      if (adapters == null || adapters.Count == 0)
      {
        _logger.LogWarning("Currently there are no archiving target system adapters configured. Archiving requests will not be processed.");
        return true;
      }

      foreach (var item in adapters)
      {
        var adapter = _adapterResolver.Invoke(item.AdapterType);

        if (!adapter.Initialize(item))
        {
          _logger.LogError("Failed to initialize adapter {adapter} in config set {id} for module {client}", item.AdapterType, item.Identifier, item.ModuleId);
          return false;
        }
        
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
