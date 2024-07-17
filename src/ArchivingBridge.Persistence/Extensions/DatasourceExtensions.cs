// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Reflection;
using Bosch.Foundation.Database.EfHelpers;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Configuration;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;

public static class DatasourceExtensions
{
  private const string DS_SECTION_NAME = "activeDataSource";
  private const string DS_DEFAULTNAME = "bufferSQL";

  public static void SetupDatasources(this IServiceProvider serviceProvider)
  {
    using var serviceScope = serviceProvider.GetService<IServiceScopeFactory>()?.CreateScope();
    var configCtx = serviceScope?.ServiceProvider.GetRequiredService<ConfigSettingsDbContext>();
    configCtx?.CheckBeforeMigrate();
    configCtx?.Database.Migrate();

    var exportCtx = serviceScope?.ServiceProvider.GetRequiredService<ExportBufferDbContext>();
    exportCtx?.Database.Migrate();

    var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SetupDataSources");
    logger.LogWarning("The service will now exit because it is configured with [Migrate=true].");
  }

  public static void AddDatasources(this IServiceCollection services, IConfiguration configuration)
  {
    // Adde generic conn-string accessor
    services.AddSingleton<IDatasourceConfig, DatasourceConfigProvider>();

    // Note:
    // For the case the module is being cut into different parts/services (e.g. import & export services, or different adapter services)
    // the specific data source name to use needs to be configured explicitly.
    // "Default" will be used 
    var sectionName = GetDataSourceSection(configuration);

    var section = configuration.GetDatasourceSection().GetSection(sectionName);
    var dsOpt = section.Get<DatasourceInfo>().GetOptions();

    Console.WriteLine(section.Get<DatasourceInfo>().ConnectionString);


    services.AddConfigSettingsDatasource(opt =>
                                         {
                                           opt.ConfigureDbContext = dsOpt;
                                         });

    services.AddExportBufferDatasource(opt =>
                                       {
                                         opt.ConfigureDbContext = dsOpt;
                                       });
  }

  /// <summary>
  /// Loads the currently configured data-layer type assembly and initializes an appropriate builder context.
  /// </summary>
  /// <param name="ds">The datasource configuration instance.</param>
  /// <returns>Context builder handler.</returns>
  public static Action<DbContextOptionsBuilder> GetOptions(this DatasourceInfo ds)
  {
    var type = Assembly.Load(ds.MigrationAssembly)?.GetType(ds.InitTypeName);

    var inst = Activator.CreateInstance(type) as IDatasourceActivator<DbContextOptionsBuilder>;

    return builder => inst?.Initialize(builder, ds);
  }

  //private static EntityTypeBuilder<TEntity> ToTable<TEntity>(this EntityTypeBuilder<TEntity> entityTypeBuilder, DbTableConfig configuration) where TEntity : class
  //{
  //  if (!string.IsNullOrWhiteSpace(configuration.Schema))
  //    return entityTypeBuilder.ToTable(configuration.Name, configuration.Schema);
  //  return entityTypeBuilder.ToTable(configuration.Name);
  //}

  #region Datasource: ConfigSettings 

  /// <summary>
  /// Configures EF implementation of IConfigDataRepo.
  /// </summary>
  /// <param name="services">The services.</param>
  /// <param name="optionsAction">The store options action.</param>
  /// <returns></returns>
  public static IServiceCollection AddConfigSettingsDatasource(this IServiceCollection services, Action<ConfigSettingsOptions>? optionsAction = null)
  {
    return services.AddConfigSettingsDatasource<ConfigSettingsDbContext>(optionsAction);
  }

  /// <summary>
  /// Configures EF implementation of IClientStore, IResourceStore, and ICorsPolicyService with IdentityServer.
  /// </summary>
  /// <typeparam name="TContext">The IConfigurationDbContext to use.</typeparam>
  /// <param name="services">The services.</param>
  /// <param name="optionsAction">The store options action.</param>
  /// <returns></returns>
  public static IServiceCollection AddConfigSettingsDatasource<TContext>(this IServiceCollection services, Action<ConfigSettingsOptions>? optionsAction = null) where TContext : DbContext, IConfigSettingsDbContext
  {
    var options = new ConfigSettingsOptions();
    services.AddSingleton(options);
    optionsAction?.Invoke(options);

    if (options.ResolveDbContextOptions != null)
      services.AddDbContext<TContext>(options.ResolveDbContextOptions, ServiceLifetime.Transient, ServiceLifetime.Transient);
    else
      services.AddDbContext<TContext>(dbCtxBuilder =>
                                      {
                                        var configureDbContext = options.ConfigureDbContext;
                                        if (configureDbContext == null)
                                          return;
                                        configureDbContext(dbCtxBuilder);
                                      }, ServiceLifetime.Transient, ServiceLifetime.Transient);

    services.AddTransient<IConfigSettingsDbContext, TContext>();

    return services;
  }

  #endregion

  #region Datasource: ExportBuffer 

  /// <summary>
  /// Configures EF implementation of IConfigDataRepo.
  /// </summary>
  /// <param name="services">The services.</param>
  /// <param name="optionsAction">The store options action.</param>
  /// <returns></returns>
  public static IServiceCollection AddExportBufferDatasource(this IServiceCollection services, Action<ExportBufferOptions>? optionsAction = null)
  {
    return services.AddExportBufferDatasource<ExportBufferDbContext>(optionsAction);
  }

  /// <summary>
  /// Configures EF implementation of IClientStore, IResourceStore, and ICorsPolicyService with IdentityServer.
  /// </summary>
  /// <typeparam name="TContext">The IConfigurationDbContext to use.</typeparam>
  /// <param name="services">The services.</param>
  /// <param name="optionsAction">The store options action.</param>
  /// <returns></returns>
  public static IServiceCollection AddExportBufferDatasource<TContext>(this IServiceCollection services, Action<ExportBufferOptions>? optionsAction = null) where TContext : DbContext, IExportBufferDbContext
  {
    var options = new ExportBufferOptions();
    services.AddSingleton(options);
    optionsAction?.Invoke(options);

    if (options.ResolveDbContextOptions != null)
      services.AddDbContext<TContext>(options.ResolveDbContextOptions, ServiceLifetime.Transient, ServiceLifetime.Transient);
    else
      services.AddDbContext<TContext>(dbCtxBuilder =>
                                      {
                                        var configureDbContext = options.ConfigureDbContext;
                                        if (configureDbContext == null)
                                          return;
                                        configureDbContext(dbCtxBuilder);
                                      }, ServiceLifetime.Transient, ServiceLifetime.Transient);

    services.AddTransient<IExportBufferDbContext, TContext>();

    return services;
  }

  #endregion

  /// <summary>
  /// Sets a specific field value according to the provided target value.
  /// Normally this method is used to apply new values to DB entities before the essential update operation.
  /// Especially empty or whitespace strings are evaluated to target value to "null".
  /// </summary>
  /// <param name="obj">The object.</param>
  /// <param name="name">The property name.</param>
  /// <param name="val">The target value.</param>
  public static void SetFieldVal(this object obj, string name, string val)
  {
    if (val == null) return;

    var prop = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
    if (null != prop && prop.CanWrite)
    {
      if (val.IsEmptyOrWhiteSpace())
        prop.SetValue(obj, null);
      else
        prop.SetValue(obj, val);

    }
  }

  private static bool IsEmptyOrWhiteSpace(this string value) =>
    value.All(char.IsWhiteSpace);

  private static string GetDataSourceSection(IConfiguration configuration)
  {
    var res = configuration[DS_SECTION_NAME];
    if (!string.IsNullOrWhiteSpace(res)) return res;

    return DS_DEFAULTNAME;
  }
}
