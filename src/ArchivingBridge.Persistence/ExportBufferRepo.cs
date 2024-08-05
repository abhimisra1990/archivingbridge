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
        return _mapper.Map<ExportDataRecord>(res);
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"ExportBufferRepo.Acquire : {ex}");
    }
    return null!;
  }

  /// <inheritdoc />
  public async Task<bool> UpdateState(Guid recordId, ExportState state, string? message, string? customData = null, Guid? bundleId = null)
  {
    _logger.LogDebug($"Updating state in database for record id: \"{recordId}\".");

    var item = await _dbContext.ExportBuffer.FindAsync(recordId);

    if (item == null) return false;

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

    return res > 0;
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
        ContentData = record.ContentData,
        ContentMetaInfo = record.ContentMetaInfo,
        LastChanged = DateTimeOffset.Now
      };

      Console.WriteLine($"ContentHash- : {record.ContentHash}");
      Console.WriteLine($"record.ContentData : {record.ContentData}");
      Console.WriteLine($"record.ContentData.length : {record.ContentData?.Length}");
      Console.WriteLine(($"Storing export buffer item with Identifier: \"{entity.Identifier}\",  ConfigKey: \"{entity.ConfigKey}\", ContentId: \"{entity.ContentId}\", ContentType: \"{entity.ContentType}\", " +
                       $"ContentData: \"{entity.ContentData}\", ContentMetaInfo: \"{entity.ContentMetaInfo}\", LastChanged: \"{entity.LastChanged}\" into database."));
      _logger.LogDebug($"Storing export buffer item with Identifier: \"{entity.Identifier}\",  ConfigKey: \"{entity.ConfigKey}\", ContentId: \"{entity.ContentId}\", ContentType: \"{entity.ContentType}\", " +
                       $"ContentData: \"{entity.ContentData}\", ContentMetaInfo: \"{entity.ContentMetaInfo}\", LastChanged: \"{entity.LastChanged}\" into database.");

      var item = _dbContext.ExportBuffer.Add(entity);

      var res = await _dbContext.SaveChangesAsync(CancellationToken.None);
      Console.WriteLine($"after ExportBuffer savechanges- : {res}");
      if (res > 0) return item.Entity.Identifier;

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
    var ts = DateTimeOffset.Now.AddHours(-minAge);

    var items = from b in _dbContext.ExportBuffer
                where b.ConfigKey.Equals(configKey) &&
                      (b.LastChanged < ts)
                select b;

    if (!items.Any()) return null;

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
      return identifier;

    return Guid.Empty;
  }

  /// <inheritdoc />
  public async Task<List<ExportDataBundle>> GetBundles(Guid configKey, ExportBundleState? state, int? minAge = null)
  {
    // Query for all bundles for the provided configuration key
    var sourceBundles = from b in _dbContext.ExportBundles
                        where b.ConfigKey.Equals(configKey)
                        select b;

    // Return if no data was found
    if (!sourceBundles.Any()) return new List<ExportDataBundle>();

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

    if (bundles == null) return new List<ExportDataBundle>();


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

    return resList;

  }

  /// <inheritdoc />
  public async Task<bool> UpdateBundle(Guid identifier, ExportBundleState? state = null, List<Guid>? bufferItems = null, string? customData = null)
  {
    var bundle = await _dbContext.ExportBundles.FindAsync(identifier);
    if (bundle == null) return false;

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

    if (res > 0) return true;

    return false;
  }

  /// <inheritdoc />
  public async Task<bool> DeleteBundle(Guid identifier, bool includeReferences = true)
  {
    _logger.LogDebug($"Deleting bundle with identifier: \"{identifier}\".");

    var bundle = await _dbContext.ExportBundles.FindAsync(identifier);
    if (bundle == null) return false;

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
    if (res > 0) return true;

    return false;
  }

  /// <inheritdoc />
  public async Task<bool?> DeleteBufferItem(Guid identifier)
  {
    var item = await _dbContext.ExportBuffer.FindAsync(identifier);
    if (item == null)
      return null; // No matching item found;

    _dbContext.ExportBuffer.Remove(item);

    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);
    if (res > 0) return true;

    return false;
  }

  #region Private Methods

  private void AddTransactionItem(Guid identifier, string? instanceId)
  {
    try
    {
      Console.WriteLine("ExportBufferRepo: AddTransactionItem: inside...");
      _dbContext.ExportTransactions.Add(new ExportTransactionItem() { CreatedDate = DateTimeOffset.Now, ExportItemId = identifier, InstanceId = instanceId });
    }
    catch (Exception ex)
    {
      Console.WriteLine("ExportBufferRepo: AddTransactionItem: " + ex);
    }
  }

  private ICollection<ExportBufferItem>? GetBufferItems(ICollection<Guid>? bufferItemIds)
  {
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
