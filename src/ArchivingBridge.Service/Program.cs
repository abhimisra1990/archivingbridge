// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using System.Diagnostics.CodeAnalysis;
using Bosch.Foundation.Abstractions.Defaults;
using Bosch.Foundation.Diagnostics;
using Bosch.Foundation.ErrorHandling;
using Bosch.Foundation.Health;
using Bosch.Foundation.Logging.Extensions;
using Bosch.Foundation.Logging.Json;
using Bosch.Foundation.OpenId.Macma;
using Bosch.Foundation.SCS.PortalRegistration;
using Bosch.Foundation.Security.Api;
using Bosch.Foundation.ServiceClient;
using Bosch.Foundation.Tenant;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts;
using Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Mapping;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
using Bosch.Nexeed.ArchivingBridge.Service.Extensions;
using Bosch.Nexeed.ArchivingBridge.Services;
using Bosch.Nexeed.ArchivingBridge.WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Set logging to IAS logging (unless in development)
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));

if (builder.Environment.IsDevelopment())
{
  builder.Logging.AddConsole();
}
else
{
  //Add configuration from appsettings and environment variables
  builder.Configuration.AddCommonConfiguration();
  builder.Logging.AddNiasJsonLogging();
}
AddPortalConfiguration(builder.Configuration);

builder.Services.AddLogging();
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ### Init data sources
builder.Services.AddDatasources(builder.Configuration);

var sHeaderOpt = new RecommendedSecurityHeaderOptions();

// Just use essential config if migrating only
var migrateOnly = builder.Configuration.GetSection("Migrate").Value?.ToLower() == "true";
var messagingEnabled = builder.Configuration.GetSection("MessagingEnabled").Value?.ToLower() == "true";
if (!migrateOnly)
{
  // ### Configure general runtime settings
  builder.Services.Configure<RuntimeConfig>(builder.Configuration);

  // ### Default service info
  builder.Services.AddFoundationInformationDefaultImplementation();

  //Configure security headers
  var cspOptions = SwaggerExtensions.GetDefaultCspOptionsForSwagger(builder.Configuration.GetValue<string>(GlobalConst.AuthResources.OPENID_SERVICEURL_CONFIG_NAME));
  cspOptions.ScriptSupportUnsafeInline = true;
  cspOptions.DefaultSourcesSupportSelf = true;
  cspOptions.FormActionsSupportSelf = true;
  cspOptions.FrameAncestorsSupportSelf = true;
  sHeaderOpt.CspOptions = cspOptions;
  builder.Services.AddSecurityHeaders(sHeaderOpt);

  // MediatR
  builder.Services.AddMediatRAssemblies();

  // ### Archiving "Target system adapters"
  builder.Services.AddArchivingSystemAdapters();

  // Add services to the container.
  builder.Services.AddControllers(options =>
  {
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable = true;
  })
  .AddWebApiControllers()
  .AddControllersAsServices();

  builder.Services.AddCorrelationIdAccessor(builder.Configuration);
  builder.Services.AddHttpContextAccessor();

  string defaultTenantNo = builder.Configuration.GetValue<string>(DefaultTenantConfig.CONFIG_KEY + ":Tenant0")!;
  builder.Services.Configure<DefaultTenantConfig>(t =>
  {
    t.Tenant0 = defaultTenantNo;
  });
  builder.Services.AddTenantManagement();

  // ### Add Auth(z)
  builder.Services.AddMacmaAclAuth(builder.Configuration);

  // ### DAL accessors
  builder.Services.AddTransient<IConfigDataRepo, ConfigDataRepo>();
  builder.Services.AddTransient<IExportBufferRepo, ExportBufferRepo>();

  // ### Health checks
  builder.Services.AddFoundationHealth(builder.Configuration);
  if (builder.Environment.IsDevelopment())
  {
    builder.SetupSwagger(builder.Configuration);
  }
  // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
  builder.Services.AddEndpointsApiExplorer();

  // API Versioning
  builder.Services.AddFullApiVersioning();

  // ### Export Data Handling
  builder.Services.AddDataExportHandling(builder.Configuration);

  builder.Services.AddPortalAPIsAndStartRegistration(builder.Configuration);

  builder.Services.AddMvc().AddValidationResponseHandler();
  builder.Services.AddExceptionHandlerContainer();

  builder.Services.AddRouting(options =>
  {
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
  });

  builder.Services.AddHostedService<ExportService>();

  // ### Add messaging environment
  builder.Services.AddMessaging(builder.Configuration);
}


var app = builder.Build();
var logger = app.Logger;
logger.LogLifeCycle(LifeCycleLogExtensions.LifeCycleEvents.INITIALIZATION, $"Starting {nameof(Bosch.Nexeed.ArchivingBridge).ToUpperInvariant()}.");

app.UseSecurityLogging();

if (migrateOnly)
{
  // Execute DB migrations
  app.Services.SetupDatasources();
}
else
{
  // ### Enable lifecycle logging
  app.UseLifeCycleLogging();

  ////Add security headers
  app.UseSecurityHeaders(sHeaderOpt);
  app.UseMiddleware<SecurityLoggingMiddleware>();
  app.UseMiddleware<Tenant0Middleware>();

  app.UseCorrelationIdMiddleware();

  // Setup error handling
  app.UseMiddleware<ErrorResponseMiddleware>();
  app.UseDefaultExceptionHandlers();
  app.UseHttpCommunicationExceptionHandler();

  app.UseResponseCaching();
  app.UseDefaultFiles();
  app.UseStaticFilesWithFileExtensionWhiteList(); // added in program.cs line 163
  app.UseContextPathFromPortalConfig(app.Configuration, logger);
  app.UseRouting();
  app.UseTenantMiddleware();

  app.UseApm(builder.Configuration);

  app.UseAuthentication();
  app.UseAuthorization();
  app.UseFoundationHealthEndpoint();

  // Configure the HTTP request pipeline.
  app.UseHttpsRedirection();
  app.ReplaceBaseHrefInIndexHtml(app.Configuration, logger);
  app.MapControllers();

  // Swagger
  if (builder.Environment.IsDevelopment())
  {
    app.UseFoundationSwagger();
  }
  InitializeMessaging(app, messagingEnabled);

  app.Run();
}

static void InitializeMessaging(WebApplication app, bool messagingEnabled)
{
  if (messagingEnabled)
  {
    var brokeService = app.Services.GetService<IRmqMessageBroker>();
    var initResult = brokeService?.Init()?.GetAwaiter().GetResult();
    if (initResult?.IsSuccessful == false)
    {
      app.Logger.LogError("Messaging initialization failed: {0}", initResult.ErrorMessage);
    }
  }
}
static void AddPortalConfiguration(IConfigurationBuilder builder)
{
  var additionalSettingsFile = Path.Combine(Environment.CurrentDirectory, "appsettings.Portal.json");
  var isExists = File.Exists(additionalSettingsFile);
  if (isExists)
  {
    builder.AddJsonFile(additionalSettingsFile, true, true);
  }
}

[ExcludeFromCodeCoverage]
public static partial class Program { }
