// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using AutoMapper;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Persistence;

public class ExportBufferRepo : DataRepoBase<IExportBufferDbContext>, IExportBufferRepo
{
  /// <inheritdoc />
  public ExportBufferRepo(ILogger<ExportBufferRepo> logger, IExportBufferDbContext dbContext, IMapper mapper) : base(logger, dbContext, mapper) { }

  /// <inheritdoc />
  public async Task<ExportDataRecord> Acquire(Guid recordId, string? instanceId)
  {
    try
    {
      AddTransactionItem(recordId, instanceId);
      await _dbContext.SaveChangesAsync(CancellationToken.None);

      var res = await _dbContext.ExportBuffer.FindAsync(recordId);
      if (res != null)
      {
        _logger.LogInformation($"Record with ID: {recordId} acquired successfully.");
        return _mapper.Map<ExportDataRecord>(res);
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"ExportBufferRepo.Acquire : {ex}");
      _logger.LogWarning($"Record with ID: {recordId} not found.");
    }
    return null!;
  }

  /// <inheritdoc />
  public async Task<bool> UpdateState(Guid recordId, ExportState state, string? message, string? customData = null, Guid? bundleId = null)
  {
    _logger.LogDebug($"Updating state in database for record id: \"{recordId}\".");

    var item = await _dbContext.ExportBuffer.FindAsync(recordId);

    if (item == null)
    {
      _logger.LogWarning($"Record with ID: {recordId} not found.");
      return false;
    }

    item.ArchivingState = (short)state;
    item.LastChanged = DateTimeOffset.Now;

    // TODO: Check state and set arch date if state is final!
    if (state == ExportState.Failed)
    {
      item.LastMessage = message;
      item.RetryCount = item.RetryCount++;
    }

    if (state == ExportState.Committed)
    {
      item.ArchivingDate = DateTimeOffset.Now;
      // TODO: Check if related "transaction record" should be removed here
    }

    if (customData != null && item.ExportTrxItem != null)
      item.CustomData = customData;

    if (bundleId != null)
    {
      if (bundleId.Value == Guid.Empty)
        item.BundleId = null;
      else
      {
        if (item.BundleId != bundleId.Value)
          item.BundleId = bundleId.Value;
      }
    }

    _dbContext.ExportBuffer.Update(item);

    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);

    if (res > 0)
    {
      _logger.LogInformation($"State updated successfully for record ID: {recordId}.");
      return true;
    }

    _logger.LogWarning($"Failed to update state for record ID: {recordId}.");
    return false;
  }

  /// <inheritdoc />
  public async Task<Guid> Create(ExportDataRecord record)
  {
    try
    {
      Console.WriteLine("ExportBufferRepo: create :Inside..");
      var entity = new ExportBufferItem
      {
        Identifier = Guid.NewGuid(),
        ConfigKey = record.ConfigKey,
        ContentId = record.ContentId,
        ContentHash = record.ContentHash,
        ContentType = record.ContentType,
        ContentData = record?.ContentData!,
        ContentMetaInfo = record?.ContentMetaInfo,
        LastChanged = DateTimeOffset.Now
      };

      Console.WriteLine($"ContentHash- : {record?.ContentHash}");
      Console.WriteLine($"record.ContentData : {record?.ContentData}");
      Console.WriteLine($"record.ContentData.length : {record?.ContentData?.Length}");
      Console.WriteLine(($"Storing export buffer item with Identifier: \"{entity.Identifier}\",  ConfigKey: \"{entity.ConfigKey}\", ContentId: \"{entity.ContentId}\", ContentType: \"{entity.ContentType}\", " +
                       $"ContentData: \"{entity.ContentData}\", ContentMetaInfo: \"{entity.ContentMetaInfo}\", LastChanged: \"{entity.LastChanged}\" into database."));
      _logger.LogDebug($"Storing export buffer item with Identifier: \"{entity.Identifier}\",  ConfigKey: \"{entity.ConfigKey}\", ContentId: \"{entity.ContentId}\", ContentType: \"{entity.ContentType}\", " +
                       $"ContentData: \"{entity.ContentData}\", ContentMetaInfo: \"{entity.ContentMetaInfo}\", LastChanged: \"{entity.LastChanged}\" into database.");

      var item = _dbContext.ExportBuffer.Add(entity);

      var res = await _dbContext.SaveChangesAsync(CancellationToken.None);
      Console.WriteLine($"after ExportBuffer savechanges- : {res}");
      if (res > 0)
      {
        _logger.LogInformation($"Export buffer item created successfully with Identifier: {item.Entity.Identifier}.");
        return item.Entity.Identifier;
      }

      _logger.LogWarning($"Failed to create export buffer item.");
      return Guid.Empty;
    }
    catch (Exception ex)
    {
      Console.WriteLine($"ExportBufferRepo: create : {ex}");
      return Guid.Empty;
    }
  }

  public async Task<ICollection<ExportDataRecord>?> GetPendingBufferItems(Guid configKey, int minAge)
  {
    _logger.LogDebug($"Retrieving pending buffer items for ConfigKey: {configKey} with minimum age: {minAge} hours.");
    var ts = DateTimeOffset.Now.AddHours(-minAge);

    var items = from b in _dbContext.ExportBuffer
                where b.ConfigKey.Equals(configKey) &&
                      (b.LastChanged < ts)
                select b;

    if (!items.Any())
    {
      _logger.LogWarning($"No pending buffer items found for ConfigKey: {configKey}.");
      return null;
    }

    var res = new List<ExportDataRecord>();
    await items.ForEachAsync(item =>
    {
      res.Add(_mapper.Map<ExportDataRecord>(item));
    });

    return res;
  }

  /// <inheritdoc />
  public async Task<Guid> CreateBundle(Guid identifier, Guid configKey, ExportBundleState? state, List<Guid>? bufferItems = null, string? customData = null)
  {
    if (identifier == Guid.Empty) identifier = Guid.NewGuid();

    state ??= 0;

    var items = GetBufferItems(bufferItems);

    _dbContext.ExportBundles.Add(new ExportBundle
    {
      Identifier = identifier,
      ConfigKey = configKey,
      ProcState = (short)state.Value,
      DateCreated = DateTimeOffset.Now,
      LastChanged = DateTimeOffset.Now,
      BufferItems = items,
      CustomData = customData

    });

    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);
    if (res > 0)
    {
      _logger.LogInformation($"Export bundle created successfully with Identifier: {identifier}.");
      return identifier;
    }

    _logger.LogWarning($"Failed to create export bundle.");
    return Guid.Empty;
  }

  /// <inheritdoc />
  public async Task<List<ExportDataBundle>> GetBundles(Guid configKey, ExportBundleState? state, int? minAge = null)
  {
    _logger.LogDebug($"Retrieving bundles for ConfigKey: {configKey} with state: {state} and minimum age: {minAge} hours.");
    // Query for all bundles for the provided configuration key
    var sourceBundles = from b in _dbContext.ExportBundles
                        where b.ConfigKey.Equals(configKey)
                        select b;

    // Return if no data was found
    if (!sourceBundles.Any())
    {
      _logger.LogWarning($"No bundles found for ConfigKey: {configKey}.");
      return new List<ExportDataBundle>();
    }

    List<ExportBundle>? bundles = null;
    IQueryable<ExportBundle> res;

    // Apply "state" filter
    if (state != null)
    {
      res = from b in sourceBundles
            where b.ProcState == (short)state.Value
            select b;
    }
    else
    {
      res = from b in sourceBundles
            where b.ProcState < (short)ExportBundleState.Committed
            select b;
    }

    // Apply "age" filter
    res = res.If(minAge != null,
                           q =>
                             q.Where(b =>
                                       b.LastChanged < DateTimeOffset.Now.AddHours(-minAge!.Value)));

    if (res.Any())
      bundles = res.ToList();

    if (bundles == null)
    {
      _logger.LogWarning($"No bundles found after applying filters for ConfigKey: {configKey}.");
      return new List<ExportDataBundle>();
    }

    var resList = new List<ExportDataBundle>();

    foreach (var bundle in bundles)
    {
      await bundle.LoadBufferItemsAsync(_dbContext);

      var item = new ExportDataBundle
      {
        Identifier = bundle.Identifier,
        DateCreated = bundle.DateCreated,
        LastChanged = bundle.LastChanged,
        State = (ExportBundleState)bundle.ProcState,
        CustomData = bundle.CustomData,
        ExportDataRecords = new List<ExportDataRecord>()
      };

      if (bundle.BufferItems != null)
        bundle.BufferItems.ToList().ForEach(i => item.ExportDataRecords.Add(_mapper.Map<ExportDataRecord>(i)));

      resList.Add(item);
    }

    _logger.LogInformation($"Retrieved {resList.Count} bundles for ConfigKey: {configKey}.");
    return resList;
  }

  /// <inheritdoc />
  public async Task<bool> UpdateBundle(Guid identifier, ExportBundleState? state = null, List<Guid>? bufferItems = null, string? customData = null)
  {
    _logger.LogDebug($"Updating bundle with Identifier: {identifier}.");
    var bundle = await _dbContext.ExportBundles.FindAsync(identifier);
    if (bundle == null)
    {
      _logger.LogWarning($"Bundle with Identifier: {identifier} not found.");
      return false;
    }

    if (state != null)
      bundle.ProcState = (short)state.Value;

    var items = GetBufferItems(bufferItems);
    if (items != null)
    {
      if (bundle.BufferItems == null) bundle.BufferItems = new List<ExportBufferItem>();

      items.ToList().ForEach(i => bundle.BufferItems.Add(i));
    }

    if (customData != null)
    {
      bundle.CustomData = customData;
    }

    _dbContext.ExportBundles.Update(bundle);

    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);

    if (res > 0)
    {
      _logger.LogInformation($"Bundle with Identifier: {identifier} updated successfully.");
      return true;
    }

    _logger.LogWarning($"Failed to update bundle with Identifier: {identifier}.");
    return false;
  }

  /// <inheritdoc />
  public async Task<bool> DeleteBundle(Guid identifier, bool includeReferences = true)
  {
    _logger.LogDebug($"Deleting bundle with Identifier: {identifier}.");

    var bundle = await _dbContext.ExportBundles.FindAsync(identifier);
    if (bundle == null)
    {
      _logger.LogWarning($"Bundle with Identifier: {identifier} not found.");
      return false;
    }

    await bundle.LoadBufferItemsAsync(_dbContext);

    if (includeReferences)
    {
      if (bundle.BufferItems != null)
      {
        bundle.BufferItems.ToList().ForEach(i =>
        {
          i.LoadBufferItemTrx(_dbContext);

          if (i.ExportTrxItem != null)
            _dbContext.ExportTransactions.Remove(i.ExportTrxItem);
        });

        _dbContext.ExportBuffer.RemoveRange(bundle.BufferItems);

        await _dbContext.SaveChangesAsync(CancellationToken.None);
      }
    }
    else
    {
      bundle.BufferItems = null;
      _dbContext.ExportBundles.Update(bundle);
      await _dbContext.SaveChangesAsync(CancellationToken.None);
    }

    _dbContext.ExportBundles.Remove(bundle);

    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);
    if (res > 0)
    {
      _logger.LogInformation($"Bundle with Identifier: {identifier} deleted successfully.");
      return true;
    }

    _logger.LogError($"Failed to delete bundle with Identifier: {identifier}.");
    return false;
  }

  /// <inheritdoc />
  public async Task<bool?> DeleteBufferItem(Guid identifier)
  {
    _logger.LogDebug($"Deleting buffer item with Identifier: {identifier}.");
    var item = await _dbContext.ExportBuffer.FindAsync(identifier);
    if (item == null)
      return null; // No matching item found;

    _dbContext.ExportBuffer.Remove(item);

    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);
    if (res > 0) return true;

    _logger.LogWarning($"Failed to delete buffer item with Identifier: {identifier}.");
    return false;
  }

  #region Private Methods

  private void AddTransactionItem(Guid identifier, string? instanceId)
  {
    try
    {
      Console.WriteLine("ExportBufferRepo: AddTransactionItem: inside...");
      _logger.LogDebug($"Adding transaction item for Identifier: {identifier} and InstanceId: {instanceId}.");
      _dbContext.ExportTransactions.Add(new ExportTransactionItem() { CreatedDate = DateTimeOffset.Now, ExportItemId = identifier, InstanceId = instanceId });
    }
    catch (Exception ex)
    {
      Console.WriteLine("ExportBufferRepo: AddTransactionItem: " + ex);
    }
  }

  private ICollection<ExportBufferItem>? GetBufferItems(ICollection<Guid>? bufferItemIds)
  {
    _logger.LogDebug($"Retrieving buffer items for IDs: {string.Join(", ", bufferItemIds ?? new List<Guid>())}.");
    ICollection<ExportBufferItem>? items = null;

    if (bufferItemIds == null) return items;

    var bi = from b in _dbContext.ExportBuffer
             where bufferItemIds.Contains(b.Identifier)
             select b;
    if (bi.Any())
    {
      items = bi.ToList();
    }

    return items;
  }

  #endregion
}
