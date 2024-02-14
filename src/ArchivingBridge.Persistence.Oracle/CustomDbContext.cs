// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Reflection;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Options;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle;

#region CustomConfigSettingsDbContext

public class CustomConfigSettingsDbContext : ConfigSettingsDbContext
{
  internal const string CONN_STRING = @"User Id=BCI_TRC_CON_QDAB;Password=daFe61t_dAsPWort;Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=rb0orarac37.de.bosch.com)(PORT=38000)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=BCIDEV02_app.de.bosch.com)))";

  public void CheckBeforeMigrateAbs(ConfigSettingsDbContext<ConfigSettingsDbContext> ctx)
  {
    using var cnn = ctx.Database.GetDbConnection();
    var cmd = cnn.CreateCommand();
    cmd.CommandText =
      "SELECT count(*) FROM user_tab_columns WHERE table_name = 'ABR_CFG_SETTINGS' AND column_name = 'Identifier';";
    var cnt = (int)cmd.ExecuteScalar();
    if (cnt > 0)
    {
      DatabaseCreationContext.MoveData = true;
    }
  }

  public override void CheckBeforeMigrate()
  {
    using var cnn = this.Database.GetDbConnection();
    var cmd = cnn.CreateCommand();
    cmd.CommandText =
      "SELECT count(*) FROM user_tab_columns WHERE table_name = 'ABR_CFG_SETTINGS' AND column_name = 'Identifier';";
    var cnt = (int)cmd.ExecuteScalar();
    if (cnt > 0)
    {
      DatabaseCreationContext.MoveData = true;
    }
  }

  /// <inheritdoc />
  public CustomConfigSettingsDbContext(DbContextOptions<ConfigSettingsDbContext> options,
    ConfigSettingsOptions csOptions) : base(options, csOptions)
  {
    base.SetCheckBeforeAction(CheckBeforeMigrateAbs);
  }
}

public class CustomConfigSettingsDbContextFactory : IDesignTimeDbContextFactory<ConfigSettingsDbContext>
{

  /// <inheritdoc />
  public ConfigSettingsDbContext CreateDbContext(string[] args)
  {
    var opt = new DbContextOptionsBuilder<ConfigSettingsDbContext>();
    opt.UseUpperCaseNamingConvention();
    opt.UseOracle(CustomConfigSettingsDbContext.CONN_STRING, sql => sql.MigrationsAssembly(typeof(CustomConfigSettingsDbContext).GetTypeInfo().Assembly.GetName().Name));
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
    opt.UseUpperCaseNamingConvention();
    opt.UseOracle(CustomConfigSettingsDbContext.CONN_STRING, sql => sql.MigrationsAssembly(typeof(CustomExportBufferDbContext).GetTypeInfo().Assembly.GetName().Name));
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
    opt.UseUpperCaseNamingConvention();
    opt.UseOracle(CustomConfigSettingsDbContext.CONN_STRING, sql => sql.MigrationsAssembly(typeof(CustomImportBufferDbContext).GetTypeInfo().Assembly.GetName().Name));
    return new CustomImportBufferDbContext(opt.Options, new ImportBufferOptions());
  }
}

#endregion
