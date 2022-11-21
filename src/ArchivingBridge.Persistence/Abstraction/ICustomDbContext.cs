// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;

public interface ICustomDbContext : IDisposable
{
  int SaveChanges();
  Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}