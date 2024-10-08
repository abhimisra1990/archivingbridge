// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Shared.Logger;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Microsoft.Extensions.Logging;
using System;
using Exception = System.Exception;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ExportManager : IExportManager
{
  private readonly ILogger<ExportManager> _logger;
  private readonly IConfigDataRepo _configDataRepo;
  private readonly IExportMessageProcessor _exportMessageProcessor;
  private readonly ArchivingAdapterResolver _adapterResolver;

  private readonly Dictionary<Guid, IArchivingAdapter> _adapters = new();

  public ExportManager(ILogger<ExportManager> logger, IConfigDataRepo configDataRepo, IExportMessageProcessor exportMessageProcessor, ArchivingAdapterResolver adapterResolver)
  {
    _logger = logger;
    _configDataRepo = configDataRepo;
    _exportMessageProcessor = exportMessageProcessor;
    _adapterResolver = adapterResolver;
  }

  #region IExportManager Members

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
                   _logger.LogError(ex, "An error occurred in the Process method of the ExportManager class.");
                 }
                 _logger.LogWarning($"Failed to process new archiving message with ID {exportNotification.Identifier} and related config key {exportNotification.ConfigKey} by configured target system adapter.");
               });


    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred in ExportManager : Process:{ex.Message}");
    }
  }

  public bool Start()
  {
    _exportMessageProcessor.ItemProcessed += ArchivingItemProcessingRequested;

    return Initialize().GetAwaiter().GetResult();
  }

  public void Stop()
  {
    _exportMessageProcessor.ItemProcessed -= ArchivingItemProcessingRequested;
  }

  /// <inheritdoc />
  public async Task<bool> Initialize(Guid? configKey = null)
  {
    try
    {
      var moduleConfigs = _configDataRepo.ReadAll()
                                         .GetAwaiter()
                                         .GetResult();
      _logger.LogInformation("New Deployment =================== ");

      _logger.LogInformation("Archiving Module Configuration Detected and it will be processed:  {0}", moduleConfigs.Count);

            if (moduleConfigs == null || moduleConfigs.Count == 0)
      {
        _logger.LogWarning("Currently there are no active archiving module configurations. Archiving requests will not be processed.");
        return true;
      }

      var modDefinitions = new List<ModuleDefinition>();

      foreach (var item in moduleConfigs)
      {
        _logger.LogInformation("New Deployment =================== {0} ", item!.AdapterType);

        var res = await InitializeAdapter(item!, configKey);

        // Skip config element
        if (res == null) continue;

        // Break init loop because of an adapter init error
        if (!res.Value) return false;

        modDefinitions.Add(new ModuleDefinition
        {
          ConfigKey = item!.Identifier,
          ModuleId = item.ModuleId,
          TenantId = item.TenantId,
          Source = item.GetSourceModuleConfig()!,
          ContentValidation = item.GetContentDataConfig()!,
          RouteParams = item.ModuleConfiguration
        });

      }

      if (!_exportMessageProcessor.Configure(modDefinitions))
      {
        _logger.LogError("Failed to setup and configure source module definitions. For detailed information, please check related log messages");
        return false;
      }
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred in ExportManager.cs: Initialize: {ex.Message}");
      return false;
    }

    return true;
  }

  #endregion

  /// <inheritdoc />
  public virtual void Dispose()
  {
    Stop();
  }


  internal async Task<bool?> InitializeAdapter(ModuleConfig item, Guid? configKey = null)
  {
    try
    {
      IArchivingAdapter? adapter = null;
      if (configKey != null)
      {
        // Only process config set with provided config identifier - skip all others
        if (configKey.Value != item.Identifier)
        {
          return null;
        }

        if (_adapters.ContainsKey(configKey.Value))
        {
          adapter = _adapters[configKey.Value];
        }
      }


      if (adapter == null)
      {
        adapter = _adapterResolver.Invoke(item.AdapterType);
      }

      if (!adapter.Initialize(item))
      {
        _logger.LogError("Failed to initialize adapter {adapter} in config set {id} for module {client}", item.AdapterType, item.Identifier, item.ModuleId);
        return false;
      }

      if (!_adapters.ContainsKey(item.Identifier))
      {
        _adapters.Add(item.Identifier, adapter);
      }
    }
    catch (Exception ex)
    {
      _logger.LogError("_adapterResolver.Invoke- {0}", ex);
    }
    return true;
  }
  public bool RemoveIdentifierFromAdapters(Guid identifier)
  {
    if (_adapters.ContainsKey(identifier))
    {
      _adapters.Remove(identifier);
      return true;
    }
    return false;
  }

  private void ArchivingItemProcessingRequested(object? sender, ExportNotification e)
  {
    Process(e);
  }


}
