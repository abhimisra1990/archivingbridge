// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;

public interface IExportBufferDbContext : ICustomDbContext
{
  DbSet<ExportBundle> ExportBundles { get; set; }

  DbSet<ExportBufferItem> ExportBuffer { get; set; }

  DbSet<ExportTransactionItem> ExportTransactions { get; set; }

  int SaveChanges();

  Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
