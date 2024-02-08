// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;

public interface IConfigSettingsDbContext : ICustomDbContext
{
  void CheckBeforeMigrate();

  DbSet<ConfigSetting> ConfigSettings { get; set; }

}
