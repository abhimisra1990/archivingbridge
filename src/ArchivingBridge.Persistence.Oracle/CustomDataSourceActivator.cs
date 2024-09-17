// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle;

/// <summary>
/// CustomDataSourceActivator class
/// </summary>
/// <seealso>
/// <cref>Bosch.Nexeed.ArchivingBridge.Abstraction.Repository.IDatasourceActivator{Microsoft.EntityFrameworkCore.DbContextOptionsBuilder}</cref>
/// </seealso>
public class CustomDataSourceActivator : IDatasourceActivator<DbContextOptionsBuilder>
{
  /// <inheritdoc />
  public void Initialize(DbContextOptionsBuilder dbContextOptionsBuilder, IDataSourceInfo datasourceInfo)
  {
    Console.WriteLine("===connectionstring=== " + datasourceInfo.CreateConnectionString());
    DatabaseCreationContext.DatabaseType = datasourceInfo.Type;
    DatabaseCreationContext.Fill(datasourceInfo.GetTableSpace());
    dbContextOptionsBuilder.UseOracle(datasourceInfo.CreateConnectionString(), sql => sql.MigrationsAssembly(GetType()
                                                                                      .Assembly.GetName()
                                                                                      .Name));
  }
}
