// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;

public interface IImportBufferDbContext
{
  DbSet<ImportBufferItem> ImportBuffer { get; set; }
  DbSet<ImportOrder> ImportOrders { get; set; }

  int SaveChanges();
  Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
