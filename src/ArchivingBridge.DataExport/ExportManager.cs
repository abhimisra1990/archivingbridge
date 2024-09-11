// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Microsoft.Extensions.Logging;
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
                   var succeeded = _adapters[exportNotification.ConfigKey].ProcessRequest(exportNotification).GetAwaiter().GetResult();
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
      var moduleConfigs = await _configDataRepo.ReadAll();

      if (moduleConfigs == null || moduleConfigs.Count == 0)
      {
        _logger.LogWarning("Currently there are no active archiving module configurations. Archiving requests will not be processed.");
        return true;
      }

      var modDefinitions = new List<ModuleDefinition>();

      foreach (var item in moduleConfigs)
      {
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
      _logger.LogError(ex, null);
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
    if (configKey != null && configKey.Value != item.Identifier)
    {
      return null;
    }

    if (_adapters.TryGetValue(item.Identifier, out var adapter))
    {
      return true;
    }

    adapter = _adapterResolver.Invoke(item.AdapterType);

    if (!await adapter.Initialize(item))
    {
      _logger.LogError("Failed to initialize adapter {adapter} in config set {id} for module {client}", item.AdapterType, item.Identifier, item.ModuleId);
      return false;
    }

    _adapters.Add(item.Identifier, adapter);

    return true;
  }

  private void ArchivingItemProcessingRequested(object? sender, ExportNotification e)
  {
    Process(e);
  }


}
