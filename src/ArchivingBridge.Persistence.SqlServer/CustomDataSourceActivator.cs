// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.SqlServer;

/// <summary>
/// CustomDataSourceActivator class
/// </summary>
/// <seealso>
/// <cref>Bosch.Nexeed.ArchivingBridge.Abstraction.Repository.IDatasourceActivator{Microsoft.EntityFrameworkCore.DbContextOptionsBuilder}</cref>
/// </seealso>
public class CustomDataSourceActivator : IDatasourceActivator<DbContextOptionsBuilder>
{
  /// <inheritdoc />
  public void Initialize(DbContextOptionsBuilder dbContextOptionsBuilder, string connectionString)
  {
    dbContextOptionsBuilder.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(GetType()
                                                                                         .Assembly.GetName()
                                                                                         .Name));
  }
}
