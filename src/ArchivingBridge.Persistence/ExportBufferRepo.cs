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
  public ExportBufferRepo(ILogger<ExportBufferRepo> logger, IExportBufferDbContext dbContext, ITenantAccessor tenantAccessor, IMapper mapper) : base(logger, dbContext, tenantAccessor, mapper) { }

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
  public async Task<bool> UpdateState(Guid recordId, short state, string? message)
  {
    var item = await _dbContext.ExportBuffer.FindAsync(recordId);

    item.ArchivingState = state;

    // TODO: Check state and set arch date if state is final!
    item.LastMessage = message;
    item.RetryCount = item.RetryCount++;

    _dbContext.ExportBuffer.Update(item);
    var res = await _dbContext.SaveChangesAsync(CancellationToken.None);

    return res > 0;
  }


  private void AddTransactionItem(Guid identifier, string? instanceId)
  {
    _dbContext.ExportTransactions.Add(new ExportTransactionItem() { CreatedDate = DateTimeOffset.Now, ExportItemId = identifier, InstanceId = instanceId });

  }
}