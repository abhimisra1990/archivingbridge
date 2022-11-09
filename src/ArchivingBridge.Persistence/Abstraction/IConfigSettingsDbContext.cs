// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;

public interface IConfigSettingsDbContext : IDisposable
{
  DbSet<ConfigSetting> ConfigSettings { get; set; }
  int SaveChanges();
  Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
