// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;

public interface ICustomDbContext : IDisposable
{
  void CheckBeforeMigrate();

  EntityEntry<T> Entry<T>(T entity) where T : class;

  int SaveChanges();
  Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
