// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using AutoMapper;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Persistence;

public class ExportBufferRepo : DataRepoBase<IExportBufferDbContext>, IExportBufferRepo
{
  /// <inheritdoc />
  public ExportBufferRepo(ILogger<ExportBufferRepo> logger, IExportBufferDbContext dbContext, IMapper mapper) : base(logger, dbContext, mapper) { }

  /// <inheritdoc />
  public async Task<ExportDataRecord> Acquire(Guid recordId, string? instanceId)
  {
    AddTransactionItem(recordId, instanceId);
    await _dbContext.SaveChangesAsync(CancellationToken.None);
    
    var res = await _dbContext.ExportBuffer.FindAsync(recordId);
    if (res != null)
    {
      return _mapper.Map<ExportDataRecord>(res);
    }

    return null;
  }

  /// <inheritdoc />
  public async Task<bool> UpdateState(Guid recordId, ExportState state, string? message)
  {
    var item = await _dbContext.ExportBuffer.FindAsync(recordId);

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

    _dbContext.ExportBuffer.Update(item);
    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);

    return res > 0;
  }

  /// <inheritdoc />
  public async Task<Guid> Create(ExportDataRecord record)
  {
    var item = _dbContext.ExportBuffer.Add(new ExportBufferItem()
    {
      Identifier = Guid.NewGuid(),
      ConfigKey = record.ConfigKey,
      ContentId = record.ContentId,
      ContentHash = record.ContentHash,
      ContentType = record.ContentType,
      ContentData = record.ContentData,
      ContentMetaInfo = record.ContentMetaInfo,
      LastChanged = DateTimeOffset.Now
    });

    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);
    if (res > 0) return item.Entity.Identifier;

    return Guid.Empty;
  }


  private void AddTransactionItem(Guid identifier, string? instanceId)
  {
    _dbContext.ExportTransactions.Add(new ExportTransactionItem() { CreatedDate = DateTimeOffset.Now, ExportItemId = identifier, InstanceId = instanceId });

  }
}