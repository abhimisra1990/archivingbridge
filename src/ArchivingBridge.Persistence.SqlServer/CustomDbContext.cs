// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Reflection;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.SqlServer;

#region CustomConfigSettingsDbContext

public class CustomConfigSettingsDbContext : ConfigSettingsDbContext
{
  public override void CheckBeforeMigrate()
  {
    // Default is to do nothing
  }

  public const string CONN_STRING = @"Data Source=(local);Initial Catalog=AB_TEMP;Integrated Security=True";

  /// <inheritdoc />
  public CustomConfigSettingsDbContext(DbContextOptions<ConfigSettingsDbContext> options, ConfigSettingsOptions csOptions) : base(options, csOptions) { }
}

public class CustomConfigSettingsDbContextDesigner : IDesignTimeDbContextFactory<ConfigSettingsDbContext>
{

  /// <inheritdoc />
  public ConfigSettingsDbContext CreateDbContext(string[] args)
  {
    var opt = new DbContextOptionsBuilder<ConfigSettingsDbContext>();
    opt.UseSqlServer(CustomConfigSettingsDbContext.CONN_STRING, sql => sql.MigrationsAssembly(typeof(CustomConfigSettingsDbContext).GetTypeInfo().Assembly.GetName().Name));
    return new CustomConfigSettingsDbContext(opt.Options, new ConfigSettingsOptions());
  }
}

#endregion

#region CustomExportBufferDbContext

public class CustomExportBufferDbContext : ExportBufferDbContext
{
  /// <inheritdoc />
  public CustomExportBufferDbContext(DbContextOptions<ExportBufferDbContext> options, ExportBufferOptions csOptions) : base(options, csOptions) { }
}

public class CustomExportBufferDbContextDesigner : IDesignTimeDbContextFactory<ExportBufferDbContext>
{

  /// <inheritdoc />
  public ExportBufferDbContext CreateDbContext(string[] args)
  {
    var opt = new DbContextOptionsBuilder<ExportBufferDbContext>();
    opt.UseSqlServer(CustomConfigSettingsDbContext.CONN_STRING, sql => sql.MigrationsAssembly(typeof(CustomExportBufferDbContext).GetTypeInfo().Assembly.GetName().Name));
    return new CustomExportBufferDbContext(opt.Options, new ExportBufferOptions());
  }
}

#endregion

#region CustomImportBufferDbContext

public class CustomImportBufferDbContext : ImportBufferDbContext
{
  /// <inheritdoc />
  public CustomImportBufferDbContext(DbContextOptions<ImportBufferDbContext> options, ImportBufferOptions csOptions) : base(options, csOptions) { }
}

public class CustomImportBufferDbContextDesigner : IDesignTimeDbContextFactory<ImportBufferDbContext>
{

  /// <inheritdoc />
  public ImportBufferDbContext CreateDbContext(string[] args)
  {
    var opt = new DbContextOptionsBuilder<ImportBufferDbContext>();
    opt.UseSqlServer(CustomConfigSettingsDbContext.CONN_STRING, sql => sql.MigrationsAssembly(typeof(CustomImportBufferDbContext).GetTypeInfo().Assembly.GetName().Name));
    return new CustomImportBufferDbContext(opt.Options, new ImportBufferOptions());
  }
}

#endregion
